using System.Net;
using Freepark.Api.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Xunit;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using System.Net.Http.Json;

public sealed class MeldungenApiTests : IDisposable
{
    // Jeder Test bekommt einen eigenen temporären Datenbankpfad.
    private readonly string directory = Path.Combine(
        Path.GetTempPath(), "FreeparkApiTests", Guid.NewGuid().ToString("N"));

    private WebApplicationFactory<Program>? factory;

    [Fact]
public async Task Repeated_report_returns_the_original_result()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    var report = new
    {
        meldungId = Guid.NewGuid().ToString(),
        installationId = Guid.NewGuid().ToString(),
        breitengrad = 52.1205,
        laengengrad = 11.6276
    };

    // Sendet dieselbe Meldung zweimal.
    using var first = await client.PostAsJsonAsync("/api/meldungen", report);
    using var second = await client.PostAsJsonAsync("/api/meldungen", report);

    Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    Assert.Equal(HttpStatusCode.OK, second.StatusCode);

    using var firstJson = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
    using var secondJson = JsonDocument.Parse(await second.Content.ReadAsStringAsync());

    Assert.Equal("gespeichert", firstJson.RootElement.GetProperty("status").GetString());
    Assert.Equal("bereits_gespeichert", secondJson.RootElement.GetProperty("status").GetString());
    Assert.Equal(
        firstJson.RootElement.GetProperty("zeitstempel").GetString(),
        secondJson.RootElement.GetProperty("zeitstempel").GetString());

    // Prüft, dass nur eine Meldung gespeichert wurde.
    using var response = await client.GetAsync("/api/meldungen");
    using var reports = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    Assert.Equal(1, reports.RootElement.GetArrayLength());
}

[Fact]
public async Task Simultaneous_identical_reports_are_saved_once()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    var report = new
    {
        meldungId = Guid.NewGuid().ToString(),
        installationId = Guid.NewGuid().ToString(),
        breitengrad = 52.1205,
        laengengrad = 11.6276
    };
    // Startet mehrere Anfragen mit derselben Meldung.
    var tasks = Enumerable.Range(0, 10)
        .Select(_ => Task.Run(() => client.PostAsJsonAsync("/api/meldungen", report)))
        .ToArray();

    var responses = await Task.WhenAll(tasks);

    // Genau eine Anfrage speichert neu, die anderen bestätigen die vorhandene Meldung.
    Assert.Equal(1, responses.Count(response => response.StatusCode == HttpStatusCode.Created));
    Assert.Equal(9, responses.Count(response => response.StatusCode == HttpStatusCode.OK));

    // Prüft, dass alle Antworten denselben gespeicherten Zeitstempel enthalten.
    using var firstJson = JsonDocument.Parse(await responses[0].Content.ReadAsStringAsync());
    var originalTimestamp = firstJson.RootElement.GetProperty("zeitstempel").GetString();

    foreach (var response in responses)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(originalTimestamp, json.RootElement.GetProperty("zeitstempel").GetString());
    }

    // Prüft, dass nur eine Meldung gespeichert wurde.
    using var getResponse = await client.GetAsync("/api/meldungen");
    using var reports = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());

    Assert.Equal(1, reports.RootElement.GetArrayLength());

    foreach (var response in responses)
    {
        response.Dispose();
    }
}

    [Fact]
public async Task Changed_report_with_same_id_returns_conflict()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    var report = new
    {
        meldungId = Guid.NewGuid().ToString(),
        installationId = Guid.NewGuid().ToString(),
        breitengrad = 52.1205,
        laengengrad = 11.6276
    };

    // Erstellt einen zweiten Request mit derselben ID, aber anderem Breitengrad.
    var changedReport = new
    {
        meldungId = report.meldungId,
        installationId = report.installationId,
        breitengrad = 52.1206,
        laengengrad = report.laengengrad
    };

    using var first = await client.PostAsJsonAsync("/api/meldungen", report);
    using var second = await client.PostAsJsonAsync("/api/meldungen", changedReport);

    Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

    // Prüft den Fehlercode der zweiten Antwort.
    using var conflictJson = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
    Assert.Equal(
        "MELDUNGS_ID_KONFLIKT",
        conflictJson.RootElement.GetProperty("fehlercode").GetString());

    // Prüft, dass nur die ursprüngliche Meldung gespeichert ist.
    using var response = await client.GetAsync("/api/meldungen");
    using var reports = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    Assert.Equal(1, reports.RootElement.GetArrayLength());
    Assert.Equal(
        report.breitengrad,
        reports.RootElement[0].GetProperty("breitengrad").GetDouble());
}

    [Fact]
public async Task Existing_id_with_outside_location_returns_conflict()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    var report = new
    {
        meldungId = Guid.NewGuid().ToString(),
        installationId = Guid.NewGuid().ToString(),
        breitengrad = 52.1205,
        laengengrad = 11.6276
    };

    // Erstellt einen zweiten Request mit derselben ID, aber anderem Breitengrad.
    var changedReport = new
    {
        meldungId = report.meldungId,
        installationId = report.installationId,
        breitengrad = 52.52,
        laengengrad = 13.405
    };

    using var first = await client.PostAsJsonAsync("/api/meldungen", report);
    using var second = await client.PostAsJsonAsync("/api/meldungen", changedReport);

    Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

    // Prüft den Fehlercode der zweiten Antwort.
    using var conflictJson = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
    Assert.Equal(
        "MELDUNGS_ID_KONFLIKT",
        conflictJson.RootElement.GetProperty("fehlercode").GetString());

    // Prüft, dass nur die ursprüngliche Meldung gespeichert ist.
    using var response = await client.GetAsync("/api/meldungen");
    using var reports = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    Assert.Equal(1, reports.RootElement.GetArrayLength());
    Assert.Equal(
        report.breitengrad,
        reports.RootElement[0].GetProperty("breitengrad").GetDouble());
}


    [Fact]
    public async Task New_id_with_outside_location_is_rejected()
    {
        var databasePath = Path.Combine(directory, "test.db");

        // Startet die API mit einer eigenen Testdatenbank.
        factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Database:Path"] = databasePath
                        });
                });
            });

        using var client = factory.CreateClient();

        var report = new
        {
            meldungId = Guid.NewGuid().ToString(),
            installationId = Guid.NewGuid().ToString(),
            breitengrad = 52.1205,
            laengengrad = 11.6276
        };

        // Ein neuer Meldevorgang mit demselben Gerät liegt außerhalb Magdeburgs.
        var outsideReport = new
        {
            meldungId = Guid.NewGuid().ToString(),
            installationId = report.installationId,
            breitengrad = 52.52,
            laengengrad = 13.405
        };

        using var first = await client.PostAsJsonAsync("/api/meldungen", report);
        using var second = await client.PostAsJsonAsync("/api/meldungen", outsideReport);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);

        // Prüft den Fehlercode und dass nur die ursprüngliche Meldung gespeichert ist.
        using var errorJson = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
        Assert.Equal("AUSSERHALB_STADTGEBIET", errorJson.RootElement.GetProperty("fehlercode").GetString());

        using var response = await client.GetAsync("/api/meldungen");
        using var reports = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(1, reports.RootElement.GetArrayLength());
        Assert.Equal(report.meldungId, reports.RootElement[0].GetProperty("meldungId").GetString());
    }

    [Fact]
    public async Task Get_returns_an_empty_list_when_database_is_empty()
    {
        var databasePath = Path.Combine(directory, "test.db");

        // Startet die API mit einer eigenen Testdatenbank.
        factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Database:Path"] = databasePath
                        });
                });
            });

        using var client = factory.CreateClient();

        // Sendet einen GET-Request an den Abruf-Endpunkt.
        var response = await client.GetAsync("/api/meldungen");
        var body = await response.Content.ReadAsStringAsync();

        // Prüft den HTTP-Status und die leere JSON-Liste.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("[]", body);
    }


    [Fact]
    public async Task Get_returns_reports_from_different_installations()
    {
        var databasePath = Path.Combine(directory, "test.db");

        // Startet die API mit einer eigenen Testdatenbank.
        factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Database:Path"] = databasePath
                        });
                });
            });

    using var client = factory.CreateClient();

    // Erstellt ein Repository für dieselbe Testdatenbank wie die API.
    var builder = WebApplication.CreateBuilder();
    builder.Configuration["Database:Path"] = databasePath;

    var database = new SqliteDatabase(builder.Configuration, builder.Environment);
    var repository = new MeldungRepository(database);

    // Speichert zwei Meldungen von unterschiedlichen Installationen.
    var first = repository.Insert(
        Guid.NewGuid(), Guid.NewGuid(), 52.12, 11.62);

    var second = repository.Insert(
        Guid.NewGuid(), Guid.NewGuid(), 52.15, 11.65);

    // Ruft die Meldungen über die API ab.
    using var response = await client.GetAsync("/api/meldungen");
    var body = await response.Content.ReadAsStringAsync();

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    // Liest die JSON-Antwort und prüft, ob zwei Meldungen enthalten sind.
    using var json = JsonDocument.Parse(body);
    var reports = json.RootElement;

    Assert.Equal(JsonValueKind.Array, reports.ValueKind);
    Assert.Equal(2, reports.GetArrayLength());

    // Sucht jede Meldung anhand ihrer ID, unabhängig von der Reihenfolge.
    foreach (var savedReport in new[] { first, second })
    {
        var report = reports.EnumerateArray().Single(
            item => item.GetProperty("meldungId").GetGuid() == savedReport.MeldungId);

        // Prüft die Felder und Werte der Antwort.
        Assert.Equal(4, report.EnumerateObject().Count());
        Assert.Equal(savedReport.Breitengrad, report.GetProperty("breitengrad").GetDouble());
        Assert.Equal(savedReport.Laengengrad, report.GetProperty("laengengrad").GetDouble());

        var timestamp = report.GetProperty("zeitstempel").GetDateTime();
        Assert.Equal(DateTimeKind.Utc, timestamp.Kind);
        Assert.Equal(savedReport.Zeitstempel, timestamp);

        // Die Installations-ID darf nicht an die App gesendet werden.
        Assert.False(report.TryGetProperty("installationId", out _));
    }
}
[Fact]
public async Task Get_returns_a_report_saved_after_the_first_request()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    // Ruft die Meldungen vor dem Speichern ab.
    using var firstResponse = await client.GetAsync("/api/meldungen");
    var firstBody = await firstResponse.Content.ReadAsStringAsync();

    Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
    Assert.Equal("[]", firstBody);

    // Speichert eine Meldung in derselben Testdatenbank.
    var builder = WebApplication.CreateBuilder();
    builder.Configuration["Database:Path"] = databasePath;

    var database = new SqliteDatabase(builder.Configuration, builder.Environment);
    var repository = new MeldungRepository(database);

    var savedReport = repository.Insert(
        Guid.NewGuid(), Guid.NewGuid(), 52.12, 11.62);

    // Ruft die Meldungen nach dem Speichern erneut ab.
    using var secondResponse = await client.GetAsync("/api/meldungen");
    var secondBody = await secondResponse.Content.ReadAsStringAsync();

    Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);

    using var json = JsonDocument.Parse(secondBody);
    var reports = json.RootElement;

    // Prüft, ob die neue Meldung beim zweiten Abruf vorhanden ist.
    Assert.Equal(1, reports.GetArrayLength());
    Assert.Equal(savedReport.MeldungId, reports[0].GetProperty("meldungId").GetGuid());
}
[Fact]
public async Task Get_returns_an_error_when_database_read_fails()
{
    var databasePath = Path.Combine(directory, "test.db");

    // Startet die API mit einer eigenen Testdatenbank.
    factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Database:Path"] = databasePath
                    });
            });
        });

    using var client = factory.CreateClient();

    // Entfernt die Tabelle nur aus der temporären Testdatenbank,
    // damit der nächste Datenbankabruf fehlschlägt.
    var connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath
    }.ToString();

    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DROP TABLE meldungen;";
        command.ExecuteNonQuery();
    }

    // Sendet einen GET-Request, nachdem der Fehler vorbereitet wurde.
    using var response = await client.GetAsync("/api/meldungen");
    var body = await response.Content.ReadAsStringAsync();

    // Prüft, ob ein Serverfehler statt einer leeren Liste zurückkommt.
    Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

    using var json = JsonDocument.Parse(body);
    var error = json.RootElement;

    Assert.Equal("INTERNER_FEHLER", error.GetProperty("fehlercode").GetString());
    Assert.Equal(
        "Die Anfrage konnte wegen eines internen Fehlers nicht abgeschlossen werden.",
        error.GetProperty("nachricht").GetString());
}
    public void Dispose()
    {
        // Beendet den Test-Host und entfernt die temporäre Testdatenbank.
        factory?.Dispose();
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
