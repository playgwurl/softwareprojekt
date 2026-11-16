# Ticket03 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte beim SQLite-Datenmodell für Parkplatzmeldungen durchgeführt und geprüft wurden. Bearbeitet wird [Ticket03](../Tickets/Ticket03_SQLite_Datenmodell.md).

Die einzelnen Prüffälle stehen in [Ticket03 – Tests](Ticket03_Tests.md).

## Ausgangslage

- Ticket01 hat das startbare Backend und eine dauerhaft gespeicherte SQLite-Datei bereitgestellt.
- Vor Ticket03 wurde die SQLite-Datei beim Backend-Start angelegt beziehungsweise wieder geöffnet. Fachliche Tabellen und Meldungsdaten waren noch nicht vorhanden.
- Das Projekt zielt auf `.NET 8` (`net8.0`). Verwendet wurden das .NET SDK `10.0.402` und `Microsoft.Data.Sqlite` in Version `8.0.33`.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Anforderungen und Daten eingeordnet | Meldungs-ID, Installations-ID, Koordinaten und backendseitiger Zeitstempel bilden die zu speichernden Meldungsdaten. |
| SQLite-Konfiguration ergänzt | Der Datenbankpfad wird über `Database:Path` aus der Anwendungskonfiguration gelesen. Fehlende oder leere Pfadangaben führen zu einem Fehler. |
| Datenbankverbindung eingerichtet | Der konfigurierte Pfad wird zu einem absoluten Pfad aufgelöst. Das benötigte Verzeichnis wird angelegt; SQLite wird mit `ReadWriteCreate` geöffnet. |
| Datenbankschema angelegt | Die Tabelle `meldungen` speichert Meldungs-ID, Installations-ID, Breitengrad, Längengrad und Zeitstempel. Die Meldungs-ID ist Primärschlüssel; Koordinaten werden auf gültige geografische Wertebereiche begrenzt. |
| Abruf nach Installation vorbereitet | Ein Index auf `installation_id` unterstützt die Suche nach Meldungen derselben Installation. Mehrere Meldungen pro Installations-ID sind möglich. |
| Datenzugriff gekapselt | Das Repository prüft IDs und Koordinaten, ergänzt einen UTC-Zeitstempel, speichert Meldungen und kann Meldungen nach Installations-ID abrufen. |
| Datenbank beim Backend-Start initialisiert | `Program.cs` ruft `Initialize()` beim Start auf. Tabellen und Index werden nur bei Bedarf angelegt und nicht bei jedem Start zurückgesetzt. |
| Backend-Start und Prüf-Endpunkt geprüft | Das Backend startete mit dem HTTP-Launch-Profil. `http://localhost:5244/` antwortete mit `HTTP 200 OK` und `Hello World!`. |
| Repository-Tests ergänzt und ausgeführt | Sechs automatisierte Tests prüfen das erneute Öffnen der Datenbank, den Backend-Neustart, eindeutige Meldungs-IDs, mehrere Meldungen je Installation sowie ungültige IDs und Koordinaten. Alle sechs Tests waren erfolgreich. |
| Backend-Neustart mit Testdatensatz geprüft | Ein isolierter Testdatensatz in einer temporären SQLite-Datei blieb erhalten, nachdem das Backend mit dieser Datei zweimal gestartet worden war. Die lokale Anwendungsdatenbank wurde dabei nicht verwendet. |
| Solution-Build geprüft | `dotnet build .\Freepark.sln` war erfolgreich, ohne Warnungen oder Fehler. |

## Ergebnis

Das Datenbankschema und der gekapselte Datenzugriff für Meldungen sind implementiert. Backend-Start, Prüf-Endpunkt und Solution-Build wurden erfolgreich geprüft. Die automatisierten Repository-Tests bestätigen das Speichern und Wiederabrufen von Meldungen, die Validierung und die Beständigkeit eines Testdatensatzes nach erneutem Initialisieren der Datenbank sowie nach einem Backend-Neustart. Die einzelnen Prüfergebnisse stehen in [Ticket03 – Tests](Ticket03_Tests.md).
