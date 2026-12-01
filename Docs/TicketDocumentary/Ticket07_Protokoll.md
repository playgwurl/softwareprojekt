# Ticket07 – Aufbauprotokoll

Diese Doku hält die schrittweise Umsetzung von [Ticket07](../Tickets/Ticket07_Standort_und_Meldebutton.md) fest. Die Prüfungen und noch offenen Testfälle stehen in [Ticket07_Tests.md](Ticket07_Tests.md).

## Technischer Stand

Stand: 28.11.2026, Arbeitsbranch `Ticket07_Meldungen`. Die Android-App verwendet Kotlin, Jetpack Compose und MapLibre. `MainActivity.kt` ruft `MapScreen()` auf.

Die einmalige Standortabfrage mit 15 Sekunden Timeout und Messwertprüfung ist im Quelltext ergänzt. Die Standorterfassung und das Senden einer Parkplatzmeldung sind im Quelltext umgesetzt. Am 28.11.2026 zeigte die App im Emulator nach dem Melden „Parkmöglichkeit erfolgreich gemeldet“. Ein separater Datenbanknachweis und die Fehler-/Wiederholungstests stehen noch aus. Implementierung und vollständige Testabnahme werden deshalb getrennt ausgewiesen.

## Implementierung und Zweck

| Bestandteil                    | Funktion                                                                                                                                                                                                                                  |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Hauptmanifest                  | Deklariert Internet sowie genaue und ungefähre Standortberechtigung; keine Hintergrundstandortberechtigung.                                                                                                                              |
| `MapScreen.kt`               | Fragt erst beim Melden Berechtigungen an. Verlangt genaue Freigabe, startet im Vordergrund die Abfrage und zeigt Ergebnisse als Toast. `isLocating` und `isSending` verhindern innerhalb der bestehenden Ansicht parallele Vorgänge. |
| `CurrentLocationProvider.kt` | Prüft Berechtigung und Standortdienste, bevorzugt GPS und verwendet andernfalls einen eingeschalteten Netzwerkanbieter. Fragt mit `LocationManagerCompat.getCurrentLocation(...)` einmalig einen Standort ab.                          |
| Timeout und Messwertprüfung   | 15 Sekunden Wartezeit; endliche Koordinaten in geografischen Wertebereichen, vorhandene Genauigkeit von 0 bis einschließlich 50 Metern sowie Messwertalter von 0 bis einschließlich 30 Sekunden. Die Grenzwerte sind vorläufig.        |
| `LocationResult`             | Übergibt einen geeigneten Standort an `onSuccess(location)` oder einen Fehlertext an `onError(message)`.                                                                                                                             |
| `InstallationIdProvider.kt`  | Erzeugt einmalig eine UUID und speichert sie unter `installation_id` in SharedPreferences. Weitere Aufrufe lesen dieselbe ID.                                                                                                           |
| `ParkingReport.kt`           | Enthält die unveränderlichen Werte `meldungId`, `installationId`, `breitengrad` und `laengengrad`. Eine neue Meldung erhält eine neue UUID als Meldungs-ID.                                                                    |
| `PendingReportStore.kt`      | Speichert die offene Meldung als JSON in SharedPreferences und lädt sie beim Aufbau der Ansicht. Bei einem erneuten Versuch werden die gespeicherten IDs und Koordinaten verwendet.                                                      |
| `ParkingReportApi.kt`        | Sendet die vier Felder als JSON mit `POST /api/meldungen`. Netzwerkzugriff erfolgt in einem eigenen Thread, Rückmeldung über einen Handler auf dem Hauptthread. Verbindungs- und Lesezeitlimit: jeweils 10 Sekunden.                  |
| Debug-Manifest                 | `app/src/debug/AndroidManifest.xml` erlaubt HTTP für den lokalen Debug-Test. Das Hauptmanifest bleibt erhalten. Für den späteren Betrieb ist HTTPS gemäß API-Vertrag vorgesehen.                                                   |
| Lebenszyklus                   | `ON_PAUSE` und `onDispose` brechen die Standortabfrage ab. Die vorhandene Kartenbereinigung bleibt erhalten. Eine laufende Netzwerkübertragung wird dadurch nicht abgebrochen.                                                       |

## Ablauf beim Melden

1. Beim App-Start wird eine eventuell gespeicherte offene Meldung geladen, eine Standortabfrage startet noch nicht.
2. Beim Tippen auf den Meldebutton wird die genaue Berechtigung geprüft. Falls nötig werden genaue und ungefähre Berechtigung gemeinsam angefragt. Nur genaue Freigabe führt weiter.
3. Im Vordergrund prüft `startLocationReport()`, ob bereits gesucht oder gesendet wird. Ist eine offene Meldung vorhanden, wird diese erneut übertragen, ohne neue IDs oder Koordinaten zu erzeugen.
4. Für einen neuen Vorgang werden Standortdienste und Anbieter geprüft, ein Timeout geplant und ein Standort angefordert. Nur die noch aktive Abfrage verarbeitet die Antwort.
5. Nach bestandener Messwertprüfung werden Meldungs-ID, gespeicherte Installations-ID und Koordinaten zusammengeführt. Die Meldung wird lokal gespeichert und anschließend gesendet.
6. HTTP `200` oder `201` führt zur Erfolgsanzeige und zum Entfernen der offenen Meldung. Bei `400`, `409` oder `422` wird sie ebenfalls entfernt und eine Ablehnung mit HTTP-Status angezeigt.
7. Bei einem Verbindungsfehler oder sonstigen HTTP-Status bleibt die Meldung für einen erneuten Versuch erhalten. Wiederholt wird erst nach erneutem Tippen; es gibt keine automatische Sendeschleife.

## Ergebnis und verbleibende Abnahme

- Der normale Meldeablauf ist implementiert und die Erfolgsanzeige auf dem Emulator ist bestätigt.
- Noch nicht bestätigt sind Ablehnungsfälle, Timeout und Qualitätsgrenzen, Abbruch im Hintergrund, stabile Installations-ID nach Neustart sowie die unveränderte Wiederholung einer offenen Meldung einschließlich Datenbankvergleich. Einzelheiten stehen im [Testprotokoll](Ticket07_Tests.md).
