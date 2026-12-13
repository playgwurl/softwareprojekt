using System.Globalization;
using Freepark.Api.Models;
using Microsoft.Data.Sqlite;
using Freepark.Api.Validation;

namespace Freepark.Api.Storage;

// Repositry für den Zugriff auf Meldungsdaten in der SQLite
public sealed class MeldungRepository
{
       private readonly SqliteDatabase database; // Datenbank Verbindung für all Repository Methoden

    public MeldungRepository(SqliteDatabase database)
    {
        this.database = database; // Speichert die Datenbankverbindung für die Verwendung in den Methoden des Repositories
    }


// Program.cs verwendet dieses Ergebnis, um die passende HTTP-Antwort zu wählen.
public enum CreateOutcome
{
    Saved,
    ExistingId,
    OutsideCity,
    Nearby
}

public (CreateOutcome Outcome, Meldung? Report) CreateChecked(
    Guid meldungId,
    Guid installationId,
    double latitude,
    double longitude,
    bool isInsideCity,
    int repeatRadiusMeters)
{
    using var connection = database.CreateConnection();
    connection.Open();

    // Reserviert den Schreibzugriff vor dem ersten Lesen.
    // So kann eine parallele Anfrage die Radiusprüfung erst nach dieser Transaktion ausführen.
    using var transaction = connection.BeginTransaction(deferred: false);

    // Eine bekannte Meldungs-ID hat Vorrang. Program.cs vergleicht danach die gespeicherten Daten.
    var existingReport = GetById(connection, meldungId, transaction).SingleOrDefault();
    if (existingReport is not null)
    {
        return (CreateOutcome.ExistingId, existingReport);
    }

    // Bei einer neuen Meldungs-ID gilt das Ergebnis der Stadtgrenzenprüfung.
    if (!isInsideCity)
    {
        return (CreateOutcome.OutsideCity, null);
    }

    // Vergleicht nur mit Meldungen derselben Installation. Die Radiusgrenze zählt mit.
    var hasNearbyReport = GetByInstallation(connection, installationId, transaction)
        .Any(report => ReportDistance.InMeters(
            latitude, longitude,
            report.Breitengrad, report.Laengengrad) <= repeatRadiusMeters);

    if (hasNearbyReport)
    {
        return (CreateOutcome.Nearby, null);
    }

    var meldung = new Meldung(meldungId, installationId, latitude, longitude, DateTime.UtcNow);
    InsertRow(connection, meldung, transaction);
    // Erst nach dem Commit darf Program.cs die neue Speicherung bestätigen.
    transaction.Commit();

    return (CreateOutcome.Saved, meldung);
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

            // Für den einzelnen Abruf genügt die offene Verbindung ohne Transaktion.
            InsertRow(connection, meldung, transaction: null);
            return meldung;
        }
        // Führt die SQL-Abfrage auf der bereits geöffneten Verbindung des Aufrufers aus.
        // Der Aufrufer bleibt für die Verbindung und eine mögliche Transaktion zuständig.
        private static void InsertRow(
            SqliteConnection connection,
            Meldung meldung,
            SqliteTransaction? transaction)
        {

        using var command = connection.CreateCommand();
        command.Transaction = transaction; // Führt den Befehl in der Transaktion des Aufrufers aus, falls eine übergeben wurde.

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
    }
    
    // Öffnet für den eigenständigen Abruf eine SQLite-Verbindung und gibt sie danach frei.
    public List<Meldung> GetByInstallation(Guid installationId)
        {
            using var connection = database.CreateConnection();
            connection.Open();

            // Für den einzelnen Abruf genügt die offene Verbindung ohne Transaktion.
            return GetByInstallation(connection, installationId, transaction: null);
        }
        
        // Führt die SQL-Abfrage auf der bereits geöffneten Verbindung des Aufrufers aus.
        // Der Aufrufer bleibt für die Verbindung und eine mögliche Transaktion zuständig.
        private static List<Meldung> GetByInstallation(
            SqliteConnection connection,
            Guid installationId,
            SqliteTransaction? transaction)
        {
            var meldungen = new List<Meldung>();

            using var command = connection.CreateCommand();
            // Führt den Befehl in der Transaktion des Aufrufers aus, falls eine übergeben wurde.
            command.Transaction = transaction;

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

            // Für das einzelne Speichern genügt die offene Verbindung ohne Transaktion.
                return GetById(connection, meldungId, transaction: null);
            }

            // Führt die SQL-Abfrage auf der bereits geöffneten Verbindung des Aufrufers aus.
            private static List<Meldung> GetById(
                SqliteConnection connection,    //geöffnete Verbindung zur Datenbank
                Guid meldungId,                 //gesuchte Meldungs-ID
                SqliteTransaction? transaction) //optionale Transaktion, falls der Aufrufer eine übergeben hat
            {

        var meldungen = new List<Meldung>();

        using var command = connection.CreateCommand();
        command.Transaction = transaction; 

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
