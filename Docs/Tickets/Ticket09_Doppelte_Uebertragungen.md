**Reminder:** Create a separate branch for this ticket (for example, `Idempotenz_Ticket09`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Doppelte Übertragungen derselben Meldung verhindern

# Produktversion

[fd160dc](https://github.com/playgwurl/softwareprojekt/commit/fd160dc28f824787dd66146fc1f65976b2499104)

# MPM-Netzplan-Assignment

- **G:** Doppelte und wiederholte Meldungen behandeln.

# Requirement

- **FA-08:** Pro technischer Meldungs-ID höchstens einen Datensatz speichern.
- **NFA-04:** Einen Meldeerfolg erst nach dauerhafter Speicherung bestätigen.

# Ausführungsumgebung

- ASP.NET-Core-Melde-API aus Ticket05 und SQLite-Datenmodell aus Ticket03; Android-Sendeverhalten aus Ticket07.

# Systemressourcen

- Backend mit beschreibbarer SQLite-Datei; API-Tests mit wiederholt gesendeten Requests.

# Erwartetes Verhalten

- Mehrfaches Senden desselben Meldevorgangs mit unveränderter ID und unverändertem Inhalt führt zu genau einem gespeicherten Datensatz.
- Der Client erhält auch nach einem erneuten Übertragungsversuch ein nachvollziehbares Ergebnis und erzeugt für diesen Versuch keine neue Meldungs-ID.
- Ein widersprüchlicher Inhalt unter derselben ID wird nach einer dokumentierten Regel behandelt und erzeugt keinen zweiten Datensatz.
- Ein automatisierter oder reproduzierbarer Test prüft diese Fälle einschließlich eines Neustarts des Backends.

# Beobachtetes Verhalten

- Ausgangsstand: fd160dc, getestet mit einer separaten temporären SQLite-Datenbank.
- Eine gültige Meldung wurde mit POST /api/meldungen gesendet.
  Die API antwortete mit 201 Created und status: gespeichert.
- Das erneute Senden derselben Meldungs-ID und desselben Inhalts führte zu 500 Internal Server Error.
- GET /api/meldungen zeigte anschließend genau eine Meldung mit der gesendeten Meldungs-ID.
  ![1796561270300](image/Ticket09_Doppelte_Uebertragungen/1796561270300.jpg)
  ![1796561281115](image/Ticket09_Doppelte_Uebertragungen/1796561281115.jpg)

# Zusammenfassung

- Wiederholte Requests mit derselben Meldungs-ID und unverändertem Inhalt erhalten 200 bereits_gespeichert mit dem ursprünglichen Zeitstempel. Es wird kein zweiter Datensatz angelegt.
- Dieselbe Meldungs-ID mit anderer Installations-ID oder anderen gültigen Koordinaten führt zu 400 MELDUNGS_ID_KONFLIKT. Eine neue Meldungs-ID außerhalb Magdeburgs führt zu 422.
- Beim gleichzeitigen Senden identischer Requests schützt der SQLite-Primärschlüssel vor doppelten Datensätzen. Ein automatisierter Test mit zehn Requests war erfolgreich; er erzwingt jedoch nicht bei jedem Lauf die gleiche zeitliche Überschneidung.
- Die erneute Übertragung wurde auch nach einem Backend-Neustart geprüft.
- Android-Test: Eine offene Meldung wurde nach einem fehlgeschlagenen Sendeversuch beibehalten und später mit derselben ID gespeichert. Ein simulierter Verlust der Erfolgsantwort wurde geprüft, indem die offene Meldung zunächst über die API gespeichert und anschließend in der App erneut gesendet wurde. Die App zeigte Erfolg, und es blieb ein Datensatz mit der betreffenden ID.
- Alle 53 Backend-Tests waren erfolgreich. Für den Testlauf war die Ausgabe in das Windows-Ereignisprotokoll deaktiviert.