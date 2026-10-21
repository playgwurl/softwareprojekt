var builder = WebApplication.CreateBuilder(args);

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

// --- Vorratskammer (vorläufig) ---
// Eine Liste im Arbeitsspeicher mit einer Test-Meldung (mitten in Magdeburg).
// Geht verloren, sobald der Server neu startet. Später ersetzt SQLite sie.
var reports = new List<Report>
{
    new(1, 52.1205, 11.6276, DateTime.UtcNow)
};

app.MapGet("/reports", () => reports);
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