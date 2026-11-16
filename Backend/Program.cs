using Freepark.Api.Storage;

var builder = WebApplication.CreateBuilder(args);

var database = new SqliteDatabase(builder.Configuration, builder.Environment);

database.Initialize();

var app = builder.Build();

// Technischer Prüf-Endpunkt für den lokalen Start des Backends.
app.MapGet("/", () => "Hello World!");

app.Run();

