# Ticket05 – Tests der API zum Anlegen einer Meldung

Referenz: [Ticket05](../Tickets/Ticket05_API_Meldung_anlegen.md), [Aufbauprotokoll und Grenzdatenquelle](Ticket05_Protokoll.md).

## Automatisierte Tests

```bash
dotnet test Freepark.sln --no-restore
```

**40 Testfälle: 40 erfolgreich, 0 fehlgeschlagen, 0 übersprungen.**

- Testdauer: 1,7 Sekunden
- Gesamter Build-/Testaufruf 2,2 Sekunden
- Testhost .NET 8.0.34, xUnit-VSTest-Adapter 2.5.3.1.

| Gruppe                                   | Fälle | Bestätigtes Verhalten                                                                                                                    |
| ---------------------------------------- | -----: | ----------------------------------------------------------------------------------------------------------------------------------------- |
| Gültiges Request-Objekt                 |      1 | Keine Validierungsfehler.                                                                                                                 |
| Ungültige Meldungs-IDs                  |      2 | Fehlerhaftes Format und Null-UUID werden abgelehnt.                                                                                       |
| JSON-Zuordnung                           |      1 | Vereinbarte Feldnamen werden den richtigen C#-Eigenschaften zugeordnet.                                                                   |
| Koordinaten als JSON-Zeichenketten       |      2 | Jeweils Breitengrad oder Längengrad in Anführungszeichen führt zu `JsonException`.                                                   |
| Ungültige Installations-IDs             |      2 | Fehlerhaftes Format und Null-UUID werden abgelehnt.                                                                                       |
| Fehlende Pflichtfelder                   |      4 | Jedes der vier Felder wird einzeln als `null` erkannt und der Fehler zugeordnet.                                                        |
| Koordinaten außerhalb der Wertebereiche |      4 | Jeweils unterer und oberer Bereich beider Koordinaten wird geprüft.                                                                      |
| Erlaubte Grenzwerte und Null             |      5 | Vier Kombinationen der geografischen Grenzwerte sowie `(0, 0)` bestehen die allgemeine Eingabeprüfung.                                 |
| Leere IDs und Leerzeichen                |      4 | Beide IDs werden jeweils mit leerem Text und Leerzeichen abgelehnt.                                                                       |
| Polygonprüfung am Quadrat               |      7 | Innenpunkt, Außenpunkt, vier Kanten und ein Eckpunkt werden korrekt eingeordnet; Grenzpunkte sind zulässig.                             |
| Eingebundene Magdeburg-Datei             |      2 | `(52.1205, 11.6276)` wird angenommen, `(52.5200, 13.4050)` abgelehnt. Laden aus dem Test-Ausgabeordner funktioniert.                  |
| Repository                               |      6 | Speichern/Wiederöffnen, Backend-Neustart, doppelte Meldungs-ID, mehrere Meldungen je Installation, leere IDs und ungültige Koordinaten. |

25 Fälle liegen in `ParkingReportValidatorTests.cs`, 9 in `CityBoundaryValidatorTests.cs`, 6 in `UnitTest1.cs`.

## Manuelle HTTP- und Datenbankprüfungen

Die POST-Aufrufe wurden lokal an `http://localhost:5244/api/meldungen` mit `Content-Type: application/json` ausgeführt.

| Prüfung                         | Beobachtetes Ergebnis / Nachweis                                                                                                                                                                                                                                                          |
| -------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Gültige Meldung in Magdeburg    | `201 Created`, `status: gespeichert`, ID `ea45965b-67be-49cd-94fc-68b17204252c`, UTC-Zeitstempel `2026-11-18T20:08:52.307924Z`.                                                                                                                                                   |
| SQLite-Inhalt                    | SELECT zeigt genau den gültigen Datensatz mit `52.1205`, `11.6276` und ursprünglichem UTC-Zeitstempel. Die Abfrage enthielt nicht die Installations-ID; deren gespeicherter Wert wurde manuell nicht separat angezeigt.                                                             |
| Standort Berlin                  | `422`, `AUSSERHALB_STADTGEBIET`; ID `75fd836b-512c-4983-a274-e585b364c096` fehlt laut SELECT in der Datenbank.                                                                                                                                                                      |
| Installations-ID fehlt           | `400`, `UNGUELTIGE_DATEN`; COUNT für ID `352f13c4-58f2-4e88-bb6a-3a771312580a` ergibt `0`.                                                                                                                                                                                       |
| Fehlerhaftes JSON                | Nach Umstellung auf explizites `ReadFromJsonAsync`: `400` mit `fehlercode: UNGUELTIGE_DATEN` und `nachricht`; zuvor leere automatische 400-Antwort.                                                                                                                               |
| Breitengrad als Zeichenkette     | `400 UNGUELTIGE_DATEN` und kein Eintrag für ID `80f5bd59-68b1-4a25-90c3-0e69195e70b1` wurden bestätigt; keine vollständige Ausgabe nachgereicht.                                                                                                                                   |
| Persistenz nach Backend-Neustart | Vorhandene Meldung und ursprünglicher Zeitstempel wurden nach Neustart bestätigt, kein erneuter POST erforderlich.                                                                                                                                                                      |
| Gleiche ID erneut senden         | Zweiter identischer Request liefert derzeit `500 INTERNER_FEHLER`. Bestätigt den SQLite-Fehlerpfad ohne interne Details in der Antwort; noch kein vertragsgemäßer Wiederholungsfall.                                                                                                 |
| HTTPS-Zertifikat                 | `dotnet dev-certs https --check` findet gültiges localhost-Entwicklungszertifikat.                                                                                                                                                                                                     |
| HTTPS-Verbindung                 | Erster curl-Aufruf: Zertifikatsfehler 60. Vertrauen mit `dotnet dev-certs https --trust` erläutert; anschließender Schritt als erfolgreich bestätigt, abschließende vollständige curl-Ausgabe fehlt. Geprüfter Aufruf war `GET https://localhost:7244/`, kein POST über HTTPS. |
