# Ticket10 – Protokoll

- Ticket: [Wiederholte Meldungen begrenzen](../Tickets/Ticket10_Wiederholte_Meldungen_begrenzen.md) · MPM G · FA-11, NFA-05.
- Ausgangsstand: `main`, Commit `ee543bc` am 12.12.2026. Ticket07, Ticket08 und Ticket09 sind integriert.
- Bestehende Backend-Tests auf dem Ausgangsstand: 53 bestanden.
- Ist-Stand: Die App speichert eine Installations-ID. Das Repository hat mit `GetByInstallation` bereits eine Abfrage für Meldungen derselben Installation. Eine neue Meldungs-ID wird bisher ohne Radiusprüfung gespeichert, sofern die übrigen Prüfungen erfolgreich sind.

## Umsetzung

- [x] Sperrradius als Backend-Einstellung `Reporting:RepeatRadiusMeters` in `Backend/appsettings.json` hinterlegt. Startwert: 30 m. Die Prüfung soll die Grenze einschließen.
- [x] `Program.cs` liest den Wert beim Backend-Start ein und prüft, dass er eine positive ganze Zahl ist. Änderungen an der Konfiguration werden beim Neustart übernommen.
- [x] Geografischen Abstand in Metern mit der Haversine-Formel in `ReportDistance.InMeters` berechnen.
- [x] Für jede neue Meldungs-ID nach der Stadtgrenzenprüfung nur gespeicherte Punkte derselben Installation mit dem konfigurierten Radius vergleichen.
- [x] Bei einem Treffer gemäß [API-Vertrag](Ticket02_Schnittstellen.md) mit `409 MELDUNG_IN_DER_NAEHE` antworten und keinen Datensatz speichern. Der Backend-Build ist erfolgreich.
- [ ] Abfrage der Meldungs-ID, Radiusprüfung und Einfügen in derselben SQLite-Transaktion ausführen, um parallele Anfragen abzusichern.
- [ ] App-Rückmeldung prüfen. Standorterfassung bleibt an den Meldebutton gebunden.

## Geplante Prüfungen

- [ ] Vor dem Testing den ersten Implementierungsstand und die Codekommentare gemeinsam durchgehen und reviewen.
- [ ] Gleiche Installation, neue ID: innerhalb und genau auf der Grenze ablehnen, außerhalb speichern. Überlappende Radien bei einem Punktabstand über dem Grenzwert sind zulässig.
- [ ] Andere Installation, gleicher Ort: Meldung speichern.
- [ ] Gleiche Meldungs-ID und identische Daten: weiterhin `200 bereits_gespeichert`. Dieselbe Meldungs-ID mit geändertem Inhalt: weiterhin `409 MELDUNGS_ID_KONFLIKT`.
- [ ] Zwei gleichzeitige Meldungen derselben Installation mit verschiedenen IDs am selben Ort: genau eine Speicherung.
- [ ] Commit, Testdaten, Ergebnis und gegebenenfalls Emulator-Beleg ergänzen.

## Präsentation

- [ ] Haversine-Formel mathematisch erklären. Winkel in Bogenmaß umrechnen und aus dem Winkel am Erdmittelpunkt die Bogenlänge in Metern bestimmen.
- [ ] Zwei GPS-Punkte und den Bogen auf einer Kugel grafisch darstellen. Am Kartenbeispiel zeigen, wie der Abstand zum Sperrradius verglichen wird.
- [ ] Die Rechenschritte in `ReportDistance.InMeters` am Code zeigen und mit einem Koordinatenbeispiel durchrechnen.
