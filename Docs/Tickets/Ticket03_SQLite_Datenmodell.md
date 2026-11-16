**Reminder:** Create a separate branch for this ticket (for example, `Datenmodell_Ticket03`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

SQLite-Datenmodell für Parkplatzmeldungen anlegen

# Produktversion

[5f0ad11](https://github.com/playgwurl/softwareprojekt/commit/5f0ad118ba90f5cd7aa97151ec1dbcc49fb65bdb)

# MPM-Netzplan-Assignment

- **B:** Backend und SQLite-Grundlage aufbauen.

# Requirement

- **FA-07:** Meldungen mit Position und Zeitstempel dauerhaft speichern.
- **FA-08:** Eindeutigkeit der technischen Meldungs-ID im Datenmodell vorbereiten.
- **FA-11:** Die Installations-ID zu jeder Meldung speichern, damit das Backend vorhandene Meldepunkte derselben Installation für die Radiusprüfung finden kann.
- **NFA-04, NFA-06, NFA-09:** Datenbeständigkeit, sichere Konfiguration und getrennter Datenzugriff.

# Ausführungsumgebung

- C#/ASP.NET Core mit SQLite. Das Backend zielt auf .NET 8 (net8.0). Verwendet wurden das .NET SDK 10.0.402 und das Paket Microsoft.Data.Sqlite in Version 8.0.33 .

# Systemressourcen

- Lokale, dauerhaft gespeicherte SQLite-Datei; Zugriff nur über das Backend.

# Erwartetes Verhalten

- Das Backend kann ein dokumentiertes Datenbankschema für Meldungs-ID, Installations-ID, Koordinaten und Zeitstempel anlegen und verwenden.
- Die Meldungs-ID ist eindeutig. Mehrere Meldungen dürfen dieselbe Installations-ID tragen; das Schema benötigt keine Benutzerprofile.
- Gespeicherte Meldepunkte einer Installations-ID können für die Radiusprüfung aus Ticket10 abgerufen werden. Der Radius selbst muss nicht in der Datenbank gespeichert werden.
- Ein gespeicherter Testdatensatz bleibt nach einem Backend-Neustart in der SQLite-Datei erhalten. Die Datei wird beim Start nicht zurückgesetzt.
- Datenbankpfad und Einrichtung sind konfigurierbar; lokale Datenbankdateien und Geheimnisse werden nicht ins Repository aufgenommen.

# Beobachtetes Verhalten

- Vor Ticket 3 wurde die SQLite-Datei beim Start des Backends angelegt beziehungsweise wieder geöffnet und blieb nach einem Neustart erhalten. Fachliche Tabellen und Meldungsdaten waren noch nicht vorhanden.

# Zusammenfassung

* Das SQLite-Datenmodell für Parkplatzmeldungen wurde angelegt. Die Tabelle speichert Meldungs-ID, Installations-ID, Breitengrad, Längengrad und Zeitstempel. Die Meldungs-ID ist eindeutig; ein Index ermöglicht das Abrufen von Meldungen nach Installations-ID. Das Repository prüft IDs und Koordinaten, speichert neue Meldungen mit einem UTC-Zeitstempel und kann Meldungen einer Installation abrufen. Die Datenbank wird beim Start initialisiert, ohne bestehende Tabellen zurückzusetzen. Der Solution-Build war erfolgreich (0 Warnungen, 0 Fehler); alle 6 automatisierten Repository-Tests waren erfolgreich. Ein gespeicherter Testdatensatz blieb nach erneutem Initialisieren der Datenbank und nach zweimaligem Start des Backends mit derselben temporären Datenbankdatei erhalten. Prüfergebnisse sind in [Ticket03 – Tests](../TicketDocumentary/Ticket03_Tests.md) dokumentiert.
