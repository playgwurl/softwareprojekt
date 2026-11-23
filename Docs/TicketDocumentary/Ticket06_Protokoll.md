# Ticket06 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte beim Abruf von Parkplatzmeldungen durchgeführt und geprüft wurden. Bearbeitet wird [Ticket06](../Tickets/Ticket06_API_Meldungen_abrufen.md).

Die einzelnen Prüffälle stehen in [Ticket06 – Tests](Ticket06_Tests.md).

## Ausgangslage

- Ticket03 hat das SQLite-Datenmodell und das Repository für Parkplatzmeldungen bereitgestellt.
- Das Repository konnte Meldungen speichern und nach Installations-ID abrufen. Ein Endpunkt zum Abrufen aller Meldungen war noch nicht vorhanden.
- Der API-Vertrag aus [Ticket02](Ticket02_Schnittstellen.md) beschreibt den Abruf und die Antwortfelder für die Kartenansicht.
- Das Backend zielt auf `.NET 8` (`net8.0`). Für die HTTP-Tests wurde `Microsoft.AspNetCore.Mvc.Testing` in Version `8.0.33` ergänzt.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Anforderungen und Schnittstelle gelesen | `GET /api/meldungen` soll gespeicherte Meldungen auch ohne eigene Meldung bereitstellen. |
| Datenzugriff erweitert | Die Methode `GetAll()` im Repository liest alle gespeicherten Meldungen aus der SQLite-Datenbank. |
| Abruf-Endpunkt ergänzt | Der Endpunkt ruft bei jeder Anfrage die Meldungen über das Repository ab und gibt die Meldungs-ID, die Koordinaten und den Zeitstempel zurück. Die Installations-ID wird nicht ausgegeben. |
| Leere Datenbank berücksichtigt | Wenn keine Meldungen vorhanden sind, gibt der Endpunkt `200 OK` und eine leere JSON-Liste zurück. |
| Fehlerbehandlung ergänzt | Ein Fehler beim Abruf wird im Backend protokolliert. Der Endpunkt gibt eine JSON-Fehlerantwort mit HTTP-Status `500` zurück. |
| Test-Host eingerichtet | Die HTTP-Tests starten das Backend mit einer eigenen temporären SQLite-Datenbank. Testmeldungen werden über das Repository gespeichert. |
| Repository- und API-Tests ergänzt und ausgeführt | Sechs neue Tests prüfen den Abruf, die Antwortfelder, eine neu gespeicherte Meldung und die Fehlerantwort. Vor der Zusammenführung mit Ticket05 waren alle 12 Tests einschließlich der bestehenden Ticket03-Tests erfolgreich. |
| Backend und Abruf-Endpunkt geprüft | Das Backend wurde mit einer leeren temporären Datenbank gestartet. Ein manueller HTTP-Abruf von `/api/meldungen` lieferte `200 OK` und `[]`. |
| Solution-Build geprüft | `dotnet build .\Freepark.sln` war erfolgreich, ohne Warnungen oder Fehler. |
| Ticket05 mit Ticket06 zusammengeführt | Der Konflikt in `Program.cs` wurde auf dem Ticket06-Branch gelöst. Der Solution-Build und alle 46 Tests waren danach erfolgreich. |

## Ergebnis

Der Abruf-Endpunkt für Meldungen ist implementiert. Gespeicherte Meldungen können ohne eigene Meldung abgerufen werden. Die Antwort enthält die Meldungs-ID, Koordinaten und den Zeitstempel, aber keine Installations-ID. Bei einer leeren Datenbank wird eine leere Liste zurückgegeben. Fehler beim Abruf werden protokolliert und als Fehlerantwort zurückgegeben. Der Build und alle 46 automatisierten Tests waren nach der Zusammenführung mit Ticket05 erfolgreich. Der manuelle Abruf mit einer leeren Testdatenbank lieferte ebenfalls das erwartete Ergebnis. Die einzelnen Prüfergebnisse stehen in [Ticket06 – Tests](Ticket06_Tests.md).
