# Ticket03 – Tests des SQLite-Datenmodells

Reference to [Ticket03](../Tickets/Ticket03_SQLite_Datenmodell.md).

| Prüfung | Erwartetes Ergebnis | Stand |
|---|---|---|
| Solution bauen | `dotnet build .\Freepark.sln` endet ohne Fehler oder Warnungen. | Bestätigt: Build erfolgreich, 0 Warnungen und 0 Fehler. |
| Repository-Tests ausführen | `dotnet test .\Freepark.Api.Tests\Freepark.Api.Tests.csproj` führt alle Repository-Tests erfolgreich aus. | Bestätigt: 6 Tests bestanden, 0 fehlgeschlagen. |
| Backend starten und Datenbank initialisieren | `dotnet run --project .\Backend\Freepark.Api.csproj --launch-profile http` startet das Backend ohne Fehler; die Datenbankstruktur wird initialisiert. | Bestätigt: Backend startete am 15.11.2026. |
| Prüf-Endpunkt aufrufen | `Invoke-WebRequest http://localhost:5244/ -UseBasicParsing` liefert `HTTP 200 OK` und `Hello World!`. | Bestätigt. |
| Meldung speichern und Datenbank erneut öffnen | Eine gespeicherte Meldung ist nach erneutem Öffnen der Datenbank weiterhin vorhanden. | Bestätigt durch `Saved_report_is_available_after_database_is_reopened`. |
| Meldung nach Backend-Neustart erhalten | Ein gespeicherter Testdatensatz bleibt nach einem Backend-Neustart vorhanden. | Bestätigt durch `Saved_report_is_available_after_backend_restart`; der Test startet das Backend zweimal mit derselben temporären Datenbankdatei und liest den Testdatensatz anschließend aus. |
| Meldungs-ID eindeutig halten | Eine zweite Meldung mit derselben Meldungs-ID wird durch den Primärschlüssel abgewiesen. | Bestätigt durch `Duplicate_report_id_is_rejected`. |
| Mehrere Meldungen derselben Installation speichern und abrufen | Mehrere Meldungen mit derselben Installations-ID werden gespeichert und durch die Repository-Abfrage zurückgegeben. | Bestätigt durch `Multiple_reports_for_one_installation_can_be_retrieved`. |
| Ungültige IDs und Koordinaten abweisen | Leere IDs sowie Koordinaten außerhalb der geografischen Wertebereiche werden abgewiesen. | Bestätigt durch `Empty_ids_are_rejected` und `Invalid_coordinates_are_rejected`. |

Der Neustarttest verwendet eine temporäre Datenbank und ändert die lokale Anwendungsdatenbank nicht.
