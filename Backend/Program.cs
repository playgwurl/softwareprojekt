using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// SQLite-Datei liegt im data-Ordner des Backends und bleibt nach Neustarts erhalten. --> Persistenz
var databasePath = Path.Combine(
    builder.Environment.ContentRootPath, "data", "freepark.db");
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

// ReadWriteCreate öffnet eine vorhandene Datei oder legt sie beim ersten Start an.
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    Mode = SqliteOpenMode.ReadWriteCreate
}.ToString();

// Zum Start wird nur geprüft, ob die Datenbank geöffnet werden kann.
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();
}

var app = builder.Build();

// Technischer Prüf-Endpunkt für den lokalen Start des Backends.
app.MapGet("/", () => "Hello World!");

app.Run();

