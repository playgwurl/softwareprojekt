# Ticket05 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte bei der Umsetzung der API zum Prüfen und Speichern einer Parkplatzmeldung tatsächlich durchgeführt und geprüft wurden. Gelöst wird [Ticket05](../Tickets/Ticket05_API_Meldung_anlegen.md).

Die einzelnen Prüffälle stehen in [Ticket05 – Tests](Ticket05_Tests.md).

## Ausgangslage

- Die Implementierung findet auf dem Branch `Ticket05_saveParkingspot` statt.
- Das Backend nutzt ASP.NET Core mit Zielplattform `net8.0` und `Microsoft.Data.Sqlite` in Version `8.0.33`.
- `Backend/Program.cs` öffnet beim Start die SQLite-Datei `Backend/data/freepark.db`. Im aktuellen Code werden noch keine fachlichen Tabellen angelegt.
- Bisher ist ausschließlich der technische Prüf-Endpunkt `GET /` mit der Antwort `Hello World!` implementiert. Ein Endpunkt zum Entgegennehmen und Speichern von Meldungen fehlt noch.
- Ticket05 setzt das Datenmodell aus Ticket03 und den API-Vertrag aus Ticket02 voraus. Diese Grundlagen müssen vor der Umsetzung mit dem vorhandenen Stand abgeglichen werden.
- Die Radiusprüfung gehört zu Ticket10; die vollständige Behandlung wiederholter Übertragungen gehört zu Ticket09.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Ticket und Dokumentationsvorlage gelesen | Anforderungen aus Ticket05 und Aufbau von `Ticket01_Protokoll.md` sowie `Ticket01_Tests.md` geprüft. |
| Arbeitsbranch geprüft | Aktueller Branch ist `Ticket05_saveParkingspot`. |
| Backend-Ausgangsstand geprüft | Projektdatei und `Program.cs` gelesen. SQLite-Startverbindung und technischer Prüf-Endpunkt sind im Code vorhanden; Meldungsannahme, Eingabeprüfung und Speicherung sind noch nicht implementiert. Ein Laufzeittest wurde dabei nicht durchgeführt. |
| Begleitdokumentation vorbereitet | Protokoll und Testtabelle angelegt. Weitere Umsetzungsschritte und tatsächlich beobachtete Testergebnisse werden während der gemeinsamen Implementierung ergänzt. |
| Voraussetzungen für die Umsetzung abgeglichen | Auf dem aktuellen Branch ist keine Umsetzung des Datenmodells aus Ticket03 und kein konkreter API-Vertrag mit Feldnamen, Pfad und Statuscodes vorhanden. Das Sequenzdiagramm `Docs/Architecture/Parkmoeglichkeit_melden.puml` beschreibt den fachlichen Ablauf. Die Speicherung wird erst nach Abgleich mit Ticket03 angeschlossen. |
| Request-Modell angelegt | `Backend/Models/CreateParkingReportRequest.cs` beschreibt eine eingehende Meldung mit `ReportId`, `InstallationId`, `Latitude` und `Longitude`. Die Benennung ist zunächst ein Vorschlag für den API-Vertrag. IDs sind als `string?`, Koordinaten als `double?` definiert, damit fehlende Werte bei der späteren Prüfung erkennbar sind. Der Zeitstempel wird nicht von der App übernommen. Das Modell ist noch nicht an einen Endpunkt angeschlossen und validiert noch keine Eingaben. |
| Backend mit Request-Modell gebaut | `dotnet build Freepark.sln --no-restore` erfolgreich: 0 Warnungen, 0 Fehler. |
| Prüfregeln im Request-Modell ergänzt | `[Required]` kennzeichnet beide IDs und beide Koordinaten als Pflichtfelder. `[Range]` begrenzt den Breitengrad auf −90 bis 90 und den Längengrad auf −180 bis 180. Die Attribute sind im Code vorhanden; ihr expliziter Aufruf und Verhaltenstests stehen noch aus. |
| Build nach Ergänzung der Prüfregeln bestätigt | Von Sarina übermittelte Terminalausgabe: `dotnet build Freepark.sln --no-restore` erfolgreich, Gesamtdauer 1,4 Sekunden. Damit ist die Kompilierung bestätigt, noch nicht das Verhalten der Eingabeprüfung. |
| Validator angelegt und korrigiert | `Backend/Validation/ParkingReportValidator.cs` ruft die Attribute mit `Validator.TryValidateObject` und `validateAllProperties: true` auf und gibt die gefundenen Fehler als Liste zurück. Beim Anlegen wurde für `context` zunächst versehentlich eine Fehlerliste erzeugt; korrigiert zu `new ValidationContext(request)`. Die korrigierte Datei wurde eingesehen. |
| Build mit Validator bestätigt | Von Sarina übermittelte Terminalausgabe: `dotnet build Freepark.sln --no-restore` erfolgreich in 1,3 Sekunden. Die Ausführung des Validators mit konkreten Meldungen wurde noch nicht getestet. |
| Zwischenstand vor Integration von Ticket03 festgehalten | Die Bearbeitung wird auf Sarinas Wunsch bis zum Merge von Ticket03 unterbrochen. Laut Sarina ist Ticket03 durch eine Teamkollegin fertiggestellt; die Integration steht noch aus. Der vorgeschlagene POST-Endpunkt ist in der gespeicherten `Program.cs` noch nicht enthalten. Vorhanden sind Request-Modell, Prüfattribute und Validator. Commit und Push sollen diesen Zwischenstand sichern; ihre Durchführung ist noch nicht bestätigt. |

## Ergebnis

Request-Modell und Validator sind angelegt und der Backend-Build ist erfolgreich. API-Vertrag und Datenmodell müssen noch abgestimmt werden. Die Anbindung des Validators an einen Endpunkt, Speicherung und Laufzeittests stehen noch aus.

Fortsetzung nach dem Merge von Ticket03: Den integrierten Datenbankzugriff und das Schema prüfen, das Request-Modell damit abgleichen und anschließend Endpunkt und Speicherung anschließen. Ticket05 ist noch nicht abgeschlossen.
