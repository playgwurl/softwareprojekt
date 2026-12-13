# Ticket10 – Protokoll

- Ticket: [Wiederholte Meldungen begrenzen](../Tickets/Ticket10_Wiederholte_Meldungen_begrenzen.md) · MPM G · FA-11, NFA-05.
- Ausgangsstand: `main`, Commit `ee543bc` am 12.12.2026.
- Ist-Stand: Die App speichert eine Installations-ID. Das Repository hat mit `GetByInstallation` bereits eine Abfrage für Meldungen derselben Installation. Eine neue Meldungs-ID wird bisher ohne Radiusprüfung gespeichert, sofern die übrigen Prüfungen erfolgreich sind.

## Umsetzung

- [x] Sperrradius als Backend-Einstellung `Reporting:RepeatRadiusMeters` in `Backend/appsettings.json` hinterlegt. Startwert: 30 m. Die Prüfung soll die Grenze einschließen.
- [x] `Program.cs` liest den Wert beim Backend-Start ein und prüft, dass er eine positive ganze Zahl ist. Änderungen an der Konfiguration werden beim Neustart übernommen.
- [x] Geografischen Abstand in Metern mit der Haversine-Formel in `ReportDistance.InMeters` berechnen.
- [x] Für jede neue Meldungs-ID nach der Stadtgrenzenprüfung nur gespeicherte Punkte derselben Installation mit dem konfigurierten Radius vergleichen.
- [x] Bei einem Treffer gemäß [API-Vertrag](Ticket02_Schnittstellen.md) mit `409 MELDUNG_IN_DER_NAEHE` antworten und keinen Datensatz speichern. Der Backend-Build ist erfolgreich.
- [x] Abfrage der Meldungs-ID, Radiusprüfung und Einfügen laufen über `CreateChecked` in derselben SQLite-Transaktion.
- [x] App-Rückmeldung beim Melden im Emulator geprüft. Die App bestätigt erfolgreiche Meldungen und zeigt abgelehnte Meldungen mit HTTP-Status `409` an.

## Standardtests in der App

- Systemtest für FA-11 mit einer frischen Android-Testinstallation und einer isolierten SQLite-Datenbank. Eingestellter Radius: 30 m.
- Testlauf am 13.12.2026 auf Commit `24a3323`, Pixel-4a-Testemulator mit Android 15 (API 35), Backend aus der App erreichbar unter `http://10.0.2.2:5244`.
- Pro Test den GPS-Punkt im Emulator setzen, „kostenloser Parkplatz melden“ tippen und Rückmeldung sowie gespeicherte Meldungen prüfen. Nach erfolgreicher Meldung die Karte aktualisieren.

| Fall | Simulierter GPS-Punkt | Erwartetes Ergebnis | Beobachtet |
|---|---|---|---|
| T10-APP-01 – Erste Meldung | `52.12050, 11.62760` am Hasselbachplatz | Die API antwortet mit `201`. Ein neuer roter Punkt ist nach dem Aktualisieren sichtbar. | Bestanden: `201`, ein gespeicherter Datensatz und ein roter Punkt. |
| T10-APP-02 – Wiederholung am selben Punkt | Gleiche Installation, erneut `52.12050, 11.62760` | App meldet eine Ablehnung mit `409`. Das Backend legt keinen zweiten Datensatz an. | Bestanden: `409` in App und HTTP-Protokoll. Weiterhin ein Datensatz. |
| T10-APP-03 – Weiterer Punkt im Radius | Gleiche Installation, `52.12060, 11.62760` (ca. 11 m) | App meldet eine Ablehnung mit `409`. Es bleibt bei einem Datensatz. | Bestanden: GPS-Fix am vorgesehenen Punkt und Ablehnung mit `409`. Weiterhin ein Datensatz. |
| T10-APP-04 – Punkt außerhalb des Radius | Gleiche Installation, `52.12086, 11.62760` (ca. 40 m) | App bestätigt die Meldung mit `201`. Nach dem Aktualisieren ist ein zweiter Punkt sichtbar. | Bestanden: `201` mit frischem GPS-Fix. Zwei Datensätze und zwei rote Punkte. |
| T10-APP-05 – Andere Installation am selben Ort | Frische App-Installation, `52.12050, 11.62760` | App bestätigt die Meldung mit `201`. Ein weiterer Datensatz wird gespeichert. Die Kartenpunkte liegen an derselben Position. | Bestanden: neue Installations-ID bestätigt. `201`, insgesamt drei Datensätze und zwei sichtbare Positionen. |

- Für T10-APP-04 und T10-APP-05 einen GPS-Testanbieter verwendet, nachdem der Emulator beim ersten Versuch den vorherigen GPS-Fix geliefert hatte. Für T10-APP-05 nur die Daten der isolierten Test-App zurückgesetzt und die neue Installations-ID geprüft.
- Belege: HTTP-Protokoll des Test-Backends, Kontrolle per `GET /api/meldungen` und Screenshots von Ablehnung und Kartenpunkten.

## Backend-Grenzfälle für Ticket 10

- API-Test am 13.12.2026 auf Commit `24a3323`. Zwei lokale Backend-Instanzen mit frischen SQLite-Testdatenbanken gestartet. Die gespeicherten Meldungs-IDs wurden nach den POST-Anfragen über `GET /api/meldungen` geprüft.

| Fall | Prüfung | Ergebnis |
|---|---|---|
| T10-API-01 – Radiusgrenze | Bei 30 m Sperrradius neue Meldungen derselben Installation mit 29,99 m, exakt 30 m und 30,01 m Abstand senden. | Bestanden. Bei 29,99 m und genau 30 m kam `409 MELDUNG_IN_DER_NAEHE`. Bei 30,01 m kam `201`. Gespeichert blieben der Ausgangspunkt und der Punkt außerhalb des Radius. |
| T10-API-02 – Parallele Meldungen | In 12 Durchläufen je zwei zeitlich überlappende POST-Anfragen derselben Installation mit unterschiedlichen Meldungs-IDs am selben Ort senden. | Bestanden. In 12 von 12 Durchläufen kam einmal `201` und einmal `409 MELDUNG_IN_DER_NAEHE`. Pro Durchlauf wurde genau eine Meldung gespeichert. |
| T10-API-03 – Einstellbarer Radius | Dieselbe Meldedistanz von 25 m mit den beim Start gesetzten Radien 30 m und 20 m prüfen. | Bestanden. Bei 30 m kam `409 MELDUNG_IN_DER_NAEHE`, bei 20 m kam `201`. |

- Für den exakten Grenzfall ergab `ReportDistance.InMeters` genau 30 m zwischen `(52.1205, 11.6276)` und `(52.12050197, 11.628039394219575)`.  --> `(Breitengrad, Längengrad)`
- Der Testlauf deckt die Radiusregel aus Ticket 10 ab. Die Prüfung identischer oder widersprüchlicher Übertragungen unter derselben Meldungs-ID gehört zu [Ticket09](../Tickets/Ticket09_Doppelte_Uebertragungen.md).

## Wichtige Inputs für Präsentation

- [ ] Haversine-Formel mathematisch erklären. Winkel in Bogenmaß umrechnen und aus dem Winkel am Erdmittelpunkt die Bogenlänge in Metern bestimmen.
- [ ] Zwei GPS-Punkte und den Bogen auf einer Kugel grafisch darstellen. Am Kartenbeispiel zeigen, wie der Abstand zum Sperrradius verglichen wird.
- [ ] Rechenschritte in `ReportDistance.InMeters` am Code zeigen und mit einem Koordinatenbeispiel durchrechnen.
