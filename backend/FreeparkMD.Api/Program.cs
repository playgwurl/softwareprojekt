using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Sagt ASP.NET: "Wenn jemand einen AppDbContext braucht, bau ihn mit SQLite
// und der Datei reports.db."
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=reports.db"));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// AppDbContext db: ASP.NET reicht die Durchreiche automatisch an die Funktion weiter.
// ToListAsync() holt alle Zeilen der Tabelle als Liste.
app.MapGet("/reports", async (AppDbContext db) => await db.Reports.ToListAsync());

app.MapPost("/reports", async (CreateReportRequest request, AppDbContext db) =>
{
    if (request.Latitude is < -90 or > 90 || request.Longitude is < -180 or > 180)
    {
        return Results.BadRequest("Ungültige Koordinaten.");
    }

    // Id = 0 heißt: "Datenbank, vergib du die nächste freie ID."
    var report = new Report(0, request.Latitude, request.Longitude, DateTime.UtcNow);

    db.Reports.Add(report);        // vormerken
    await db.SaveChangesAsync();   // wirklich in die Datei schreiben

    return Results.Created($"/reports/{report.Id}", report);
});

// Beim Start: Existiert die Datenbankdatei samt Tabelle "Reports"? Wenn nicht, anlegen.
// "scope" ist nötig, weil der DbContext nur kurzlebig ist und sauber aufgeräumt werden muss.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// --- Datenmodell: Wie sieht EINE Meldung aus? ---
// Ein "record" ist eine kompakte Beschreibung von Daten, ohne eigene Logik.
// Jede Meldung hat eine ID, eine Koordinate (Breiten- und Längengrad)
// und den Zeitpunkt, an dem sie gemeldet wurde.
record Report(int Id, double Latitude, double Longitude, DateTime Timestamp);

// ASP.NET liest den JSON-Body und baut daraus automatisch das Objekt
record CreateReportRequest(double Latitude, double Longitude);