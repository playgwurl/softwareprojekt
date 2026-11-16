using Microsoft.Data.Sqlite;

namespace Freepark.Api.Storage;

// Verwaltet die Verbindung zur SQLite-Datenbank und initialisiert die erforderlichen Tabellen und Indizes.
public sealed class SqliteDatabase
{
    private readonly string connectionString; // Speichert die Verbindungszeichenfolge für die SQLite-Datenbank

    public SqliteDatabase(IConfiguration configuration, IHostEnvironment environment)
    {
        var confiuredPath = configuration["Database:Path"]; // Liest den konfigurierten Datenbankpfad aus der App Konfiguration

        if (string.IsNullOrWhiteSpace(confiuredPath))
        {
            throw new InvalidOperationException("Database path must be configured.");
        }

        var databasePath = Path.GetFullPath(confiuredPath, environment.ContentRootPath); // Auf absoluten Pfad auflösen.

        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!); // Ordner für die Datenbank anlegen, falls er noch nicht existiert.

        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath, // Pfad zur SQLite
            Mode = SqliteOpenMode.ReadWriteCreate // Die Datenbank wird erstellt, falls sie fehlt, und im Les und Schreibmodus geöffnet
        }.ToString();
    }
    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(connectionString);
    }
    public void Initialize() // INITIALISIERT DIE DATENBANKSTRUKTUR
    {
        using var connection = CreateConnection(); // Erstellt und öffnet eine neue Verbindung zur SQLite-Datenbank
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS meldungen (
                meldung_id TEXT NOT NULL PRIMARY KEY,
                installation_id TEXT NOT NULL,
                breitengrad REAL NOT NULL
                CHECK (breitengrad BETWEEN -90 AND 90),
                laengengrad REAL NOT NULL
                CHECK (laengengrad BETWEEN -180 AND 180),
                zeitstempel TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS ix_meldungen_installation_id ON meldungen (installation_id);
            """;
                
        command.ExecuteNonQuery(); // erstellt Tabelle und Index nur, wenn sie nicht existieren.
    }
}