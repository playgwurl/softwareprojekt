using Freepark.Api.Storage;
using Freepark.Api.Validation;
using Freepark.Api.Models;
using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Linq.Expressions;
using System.Reflection.Metadata;

var builder = WebApplication.CreateBuilder(args);

var repeatRadiusMeters = builder.Configuration.GetValue<int>(
    "Reporting:RepeatRadiusMeters");
// Prüft, ob die Konfiguration für den Wiederholungsradius korrekt ist.
if (repeatRadiusMeters <= 0)
{
    throw new InvalidOperationException(
        "Reporting:RepeatRadiusMeters muss eine positive ganze Zahl sein.");
}

// Stellt die Datenbank und das Repository für beide Endpunkte bereit.
builder.Services.AddSingleton<SqliteDatabase>(services =>
    new SqliteDatabase(
        services.GetRequiredService<IConfiguration>(),
        services.GetRequiredService<IHostEnvironment>()));

builder.Services.AddSingleton<MeldungRepository>();

// Lädt die Stadtgrenze für die Prüfung beim Anlegen einer Meldung.
var boundaryPath = Path.Combine(
    AppContext.BaseDirectory,
    "data",
    "magdeburg_simplify0.geojson");

var cityBoundaryValidator = new CityBoundaryValidator(boundaryPath);
builder.Services.AddSingleton(cityBoundaryValidator);

var app = builder.Build();

// Initialisiert die Datenbank und stellt das Repository für den Abruf bereit.
var database = app.Services.GetRequiredService<SqliteDatabase>();
database.Initialize();

var meldungRepository = app.Services.GetRequiredService<MeldungRepository>();

// Technischer Prüf-Endpunkt für den lokalen Start des Backends.
app.MapGet("/", () => "Hello World!");

// Gibt alle gespeicherten Meldungen für die Kartenansicht zurück.
app.MapGet("/api/meldungen", IResult () =>
{
    try
    {
        // kriegt aktuellen Meldungen bein jedem Abruf aus der Datenbank.
        var meldungen = meldungRepository.GetAll();

        // Wählt nur die Felder aus, die an die App gesendet werden dürfen.
        var antwort = meldungen.Select(meldung => new
        {
            meldung.MeldungId, meldung.Breitengrad, meldung.Laengengrad, meldung.Zeitstempel
        }).ToList();
        
        // Gibt die Meldungen mit HTTP 200 zurück.
        return Results.Ok(antwort);
    }
    // Error Behandlung
    catch (Exception exception)
    {
        // verwaltet den technische Fehler auf dem Backend.
        app.Logger.LogError(exception, "Meldungen konnten nicht abgerufen werden.");

        
        return Results.Json(new { fehlercode = "INTERNER_FEHLER", nachricht = "Die Anfrage konnte wegen eines internen Fehlers nicht abgeschlossen werden."}, statusCode: 500);
    }
});
app.MapPost("/api/meldungen", CreateReport);

app.Run();


/*
Endpunkt zum Anlegen einer Parkplatzmeldung:
Legt fest, was das Backend bei einer HTTP-POST-Anfrage
an "/api/meldungen" ausführt.
*/
async Task<IResult> CreateReport(HttpRequest httpRequest, MeldungRepository repository,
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

        Guid reportId = Guid.ParseExact(request.ReportId, "D");
        Guid installationId = Guid.ParseExact(request.InstallationId, "D");
        
                
            // Das Repository prüft und speichert in derselben SQLite-Transaktion.
            var result = repository.CreateChecked(
                reportId,
                installationId,
                latitude,
                longitude,
                cityBoundaryValidator.IsInside(latitude, longitude),
                repeatRadiusMeters);

            // Der Endpunkt übersetzt das Ergebnis des Repositories in eine HTTP-Antwort.
            return result switch
            {
                // Vergleicht bei bekannter ID die gespeicherten mit den übermittelten Daten.
                (MeldungRepository.CreateOutcome.ExistingId, Meldung existing) =>
                    ExistingReportResult(existing, installationId, latitude, longitude),

                (MeldungRepository.CreateOutcome.OutsideCity, _) =>
                    Results.Json(new
                    {
                        fehlercode = "AUSSERHALB_STADTGEBIET",
                        nachricht = "Meldungen sind nur innerhalb von Magdeburg möglich."
                    }, statusCode: 422),

                (MeldungRepository.CreateOutcome.Nearby, _) =>
                    Results.Json(new
                    {
                        fehlercode = "MELDUNG_IN_DER_NAEHE",
                        nachricht = "Von dieser App-Installation wurde hier bereits eine Parkmöglichkeit gemeldet."
                    }, statusCode: 409),

                // Saved wird erst nach dem Commit zurückgegeben.
                (MeldungRepository.CreateOutcome.Saved, Meldung saved) =>
                    Results.Json(new
                    {
                        meldungId = saved.MeldungId,
                        status = "gespeichert",
                        zeitstempel = saved.Zeitstempel
                    }, statusCode: 201),

                _ => throw new InvalidOperationException("Unerwartetes Ergebnis beim Speichern der Meldung.")
            };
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

static IResult ExistingReportResult(
    Meldung existingReport,
    Guid installationId,
    double latitude,
    double longitude)
{
    if (existingReport.InstallationId == installationId
        && existingReport.Breitengrad == latitude
        && existingReport.Laengengrad == longitude)
    {
        return Results.Json(new
        {
            meldungId = existingReport.MeldungId,
            status = "bereits_gespeichert",
            zeitstempel = existingReport.Zeitstempel
        }, statusCode: 200);
    }
    return Results.Json(new
    {
        fehlercode = "MELDUNGS_ID_KONFLIKT",
        nachricht = "Diese Meldungs-ID wurde bereits mit anderen Daten verwendet."
    }, statusCode: 409);
}

// Macht Program für den Test-Host zugänglich, damit die API getestet werden kann.
public partial class Program {}
