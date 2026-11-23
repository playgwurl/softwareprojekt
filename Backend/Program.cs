using Freepark.Api.Storage;
using Freepark.Api.Validation;
using Freepark.Api.Models;
using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Linq.Expressions;
using System.Reflection.Metadata;

var builder = WebApplication.CreateBuilder(args);

var database = new SqliteDatabase(builder.Configuration, builder.Environment);

database.Initialize();

// Gemeinsame Datenbankkonfiguration für das Repository bereitstellen:
builder.Services.AddSingleton(database);
builder.Services.AddSingleton<MeldungRepository>();

// Grenzdatei einmal beim Start laden:
var boundaryPath = Path.Combine(
    AppContext.BaseDirectory,
    "data",
    "magdeburg_simplify0.geojson");

var cityBoundaryValidator = new CityBoundaryValidator(boundaryPath);

builder.Services.AddSingleton(cityBoundaryValidator);

var app = builder.Build();

// Technischer Prüf-Endpunkt für den lokalen Start des Backends.
app.MapGet("/", () => "Hello World!");

app.MapPost("/api/meldungen", CreateReport);

app.Run();


/*
Endpunkt zum Anlegen einer Parkplatzmeldung:
Legt fest, was das Backend bei einer HTTP-POST-Anfrage
an "/api/meldungen" ausführt.
*/
static async Task<IResult> CreateReport(HttpRequest httpRequest, MeldungRepository repository,
                CityBoundaryValidator cityBoundaryValidator,
                ILogger<CityBoundaryValidator> logger)
{
    // Ungültige Eingaben vor jedem Datenbankzugriff ablehnen:
    try
    {
        var request = await httpRequest.ReadFromJsonAsync<CreateParkingReportRequest>();

        if ( request == null)
        {
            return Results.Json(new
            {
                fehlercode = "UNGUELTIGE_DATEN",
                nachricht = "Die Meldung enthält fehlende oder ungültige Angaben."
            }, statusCode: 400);
        }

        // Alle benötigten Eigenschaften ausdrücklich auf null prüfen:
        if (request.ReportId == null
            || request.InstallationId == null
            || request.Latitude == null
            || request.Longitude == null)
        {
            return Results.Json(new
            {
                fehlercode = "UNGUELTIGE_DATEN",
                nachricht = "Die Meldung enthält fehlende oder ungültige Angaben."
            }, statusCode: 400);
        }


        // Pflichtfelder, UUIDs und Koordinaten prüfen:
        var errors = ParkingReportValidator.Validate(request);

        if (errors.Count > 0)
        {
            return Results.Json(new
            {
                fehlercode = "UNGUELTIGE_DATEN",
                nachricht = "Die Meldung enthält fehlende oder ungültige Angaben."
            }, statusCode: 400);
        }
        
        double latitude = request.Latitude.Value;
        double longitude = request.Longitude.Value;


        if (cityBoundaryValidator.IsInside(latitude, longitude) == false)
        {
            return Results.Json(new
            {
                fehlercode = "AUSSERHALB_STADTGEBIET",
                nachricht = "Meldungen sind nur innerhalb von Magdeburg möglich."
            }, statusCode: 422);
        }

        Guid reportId = Guid.ParseExact(request.ReportId, "D");
        Guid installationId = Guid.ParseExact(request.InstallationId, "D");

        var saved = repository.Insert(reportId, installationId, latitude,longitude);

        return Results.Json(new
        {
            meldungId = saved.MeldungId,
            status = "gespeichert",
            zeitstempel = saved.Zeitstempel
        }, statusCode: 201);
    }

    catch (JsonException)
    {
        return Results.Json(new
        {
            fehlercode = "UNGUELTIGE_DATEN",
            nachricht = "Die Meldung enthält fehlende oder ungültige Angaben."
        }, statusCode: 400);
    }

    catch (SqliteException exception)
    {
        logger.LogError(exception, "Parkplatzmeldung konnte nicht gespeichert werden.");

        return Results.Json(new
        {
            fehlercode = "INTERNER_FEHLER",
            nachricht = "Die Anfrage konnte wegen eines internen Fehlers nicht abgeschlossen werden."
        }, statusCode: 500);
    }
}