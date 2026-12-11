using System.Globalization;
using Freepark.Api.Models;

namespace Freepark.Api.Storage;

// Repositry für den Zugriff auf Meldungsdaten in der SQLite
public sealed class MeldungRepository
{
       private readonly SqliteDatabase database; // Datenbank Verbindung für all Repository Methoden

    public MeldungRepository(SqliteDatabase database)
    {
        this.database = database; // Speichert die Datenbankverbindung für die Verwendung in den Methoden des Repositories
    }
    public Meldung Insert(
        Guid meldungId,
        Guid installationId,
        double breitengrad,
        double laengengrad)
    {
        // Prüft, ob die übergebenen Parameter gültig und nicht leer sind, bevor eine neue Meldung in die Datenbank eingefügt wird.
        if (meldungId == Guid.Empty || installationId == Guid.Empty)
        {
            throw new ArgumentException("IDs must not be empty.");
        }
        
        // Valididert die Koordinaten auf zulässige Werte
        if (!double.IsFinite(breitengrad) || breitengrad < -90 || breitengrad > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(breitengrad));
        }
        
        if (!double.IsFinite(laengengrad) || laengengrad < -180 || laengengrad > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(laengengrad));
        }

        // Das Backend erstellt den Zeitstempel
        var meldung = new Meldung(
            meldungId,
            installationId,
            breitengrad,
            laengengrad,
            DateTime.UtcNow);

        // Speichert die Meldung in der Datenbank
        using var connection = database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO meldungen (
                meldung_id,
                installation_id,
                breitengrad,
                laengengrad,
                zeitstempel
            ) 
            VALUES (
                $meldung_id,
                $installation_id,
                $breitengrad,
                $laengengrad,
                $zeitstempel
            );
            """;

        command.Parameters.AddWithValue("$meldung_id", meldung.MeldungId.ToString("D"));

        command.Parameters.AddWithValue("$installation_id", meldung.InstallationId.ToString("D"));

        command.Parameters.AddWithValue("$breitengrad", meldung.Breitengrad);

        command.Parameters.AddWithValue("$laengengrad", meldung.Laengengrad);

        command.Parameters.AddWithValue("$zeitstempel", meldung.Zeitstempel.ToString("o", CultureInfo.InvariantCulture));

        command.ExecuteNonQuery();
        return meldung; // Gibt die gespeicherte Meldung zurück.
    }

    public List<Meldung> GetByInstallation(Guid installationId)
    {
        // Lädt alle Meldungen für eine bestimmte Installation aus der Datenbank und gibt sie als Liste zurück.
        using var connection = database.CreateConnection();
        connection.Open();

        var meldungen = new List<Meldung>();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT meldung_id, installation_id, breitengrad, laengengrad, zeitstempel
            FROM meldungen
            WHERE installation_id = $installation_id
            ORDER BY zeitstempel, meldung_id;
            """;

        command.Parameters.AddWithValue("$installation_id", installationId.ToString("D"));

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            meldungen.Add(new Meldung(
                Guid.Parse(reader.GetString(0)),
                Guid.Parse(reader.GetString(1)),
                reader.GetDouble(2),
                reader.GetDouble(3),
                DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        }
        return meldungen; // Gibt alle Meldungen der Installation zurück, sortiert nach Zeitstempel und Meldungs-ID.
    }
    public List<Meldung> GetById(Guid meldungId)
    {
        // Lädt eine bestimmte Meldung aus der Datenbank und gibt sie zurück.
        using var connection = database.CreateConnection();
        connection.Open();

        var meldungen = new List<Meldung>();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT meldung_id, installation_id, breitengrad, laengengrad, zeitstempel
            FROM meldungen
            WHERE meldung_id = $meldung_id
            ORDER BY zeitstempel, meldung_id;
            """;

        command.Parameters.AddWithValue("$meldung_id", meldungId.ToString("D"));

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            meldungen.Add(new Meldung(
                Guid.Parse(reader.GetString(0)),
                Guid.Parse(reader.GetString(1)),
                reader.GetDouble(2),
                reader.GetDouble(3),
                DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        }
        return meldungen; // Gibt die Meldung mit der gesuchten Meldungs-ID zurück.
    }


    // Liest Berichte von allen Installationen für Ticket06
    public List<Meldung> GetAll()
    {
        // Lädt alle gespeicherten Meldungen aus der Datenbank und gibt sie als Liste zurück.
        using var connection = database.CreateConnection();
        connection.Open();

        var meldungen = new List<Meldung>();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT meldung_id, installation_id, breitengrad, laengengrad, zeitstempel
            FROM meldungen
            ORDER BY zeitstempel, meldung_id;
            """;

        using var reader = command.ExecuteReader();
        // Liest jede Zeile und fügt sie als Meldung zur Liste hinzu.
        while (reader.Read())
        {
            meldungen.Add(new Meldung(
                Guid.Parse(reader.GetString(0)),
                Guid.Parse(reader.GetString(1)),
                reader.GetDouble(2),
                reader.GetDouble(3),
                DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        }
        return meldungen; // Gibt alle Meldungen zurück, sortiert nach Zeitstempel und Meldungs-ID. 
    }
}
