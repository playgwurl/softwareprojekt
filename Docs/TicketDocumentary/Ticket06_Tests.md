# Ticket06 – Tests des Meldungsabrufs

Reference to [Ticket06](../Tickets/Ticket06_API_Meldungen_abrufen.md).

| Prüfung | Erwartetes Ergebnis | Stand |
|---|---|---|
| Solution bauen | `dotnet build .\Freepark.sln` endet ohne Fehler oder Warnungen. | Bestätigt: Build erfolgreich, 0 Warnungen und 0 Fehler. |
| Tests vor der Zusammenführung ausführen | `dotnet test .\Freepark.Api.Tests\Freepark.Api.Tests.csproj` führt die bestehenden und neuen Tests erfolgreich aus. | Bestätigt: 12 Tests bestanden, 0 fehlgeschlagen. |
| Tests nach Zusammenführung mit Ticket05 | Der Solution-Build und alle Tests sind nach der Konfliktlösung erfolgreich. | Bestätigt: Build erfolgreich; 46 Tests bestanden, 0 fehlgeschlagen. |
| Leere Datenbank über das Repository abrufen | `GetAll()` gibt eine leere Liste zurück. | Bestätigt durch `Get_all_returns_an_empty_list_when_there_are_no_reports`. |
| Meldungen verschiedener Installationen über das Repository abrufen | `GetAll()` gibt die gespeicherten Meldungen beider Installationen zurück. | Bestätigt durch `Get_all_returns_reports_from_different_installations`. |
| Leere Datenbank über die API abrufen | `GET /api/meldungen` liefert `200 OK` und `[]`. | Bestätigt durch `Get_returns_an_empty_list_when_database_is_empty` und einen manuellen HTTP-Abruf. |
| Meldungen verschiedener Installationen über die API abrufen | Die Antwort enthält beide Meldungen mit Meldungs-ID, Koordinaten und UTC-Zeitstempel. Die Installations-ID wird nicht ausgegeben. | Bestätigt durch `Get_returns_reports_from_different_installations`. Der Request enthält keine Installations-ID. |
| Neue Meldung erneut abrufen | Eine nach dem ersten Abruf gespeicherte Meldung erscheint beim nächsten Abruf. | Bestätigt durch `Get_returns_a_report_saved_after_the_first_request`. |
| Fehler beim Datenbankabruf behandeln | Der Endpunkt liefert `500` mit dem vereinbarten Fehlercode und der Nachricht statt einer leeren Liste. | Bestätigt durch `Get_returns_an_error_when_database_read_fails`. Dafür wurde die Tabelle in der Testdatenbank nach dem Start entfernt. |

Die HTTP-Tests und der manuelle Abruf verwendeten temporäre Datenbanken; die lokale Anwendungsdatenbank wurde dafür nicht verwendet. Eine gesonderte Messung der Antwortzeit wurde nicht durchgeführt.
