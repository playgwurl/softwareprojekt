using Freepark.Api.Storage;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var database = new SqliteDatabase(builder.Configuration, builder.Environment);

database.Initialize();

// Erstellt das Repository für den Zugriff auf die gespeicherten Meldungen.
var meldungRepository = new MeldungRepository(database);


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

app.Run();


public partial class Program {}

