**Reminder:** Create a separate branch for this ticket (for example, `Idempotenz_Ticket09`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Doppelte Übertragungen derselben Meldung verhindern

# Produktversion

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
- Vor Umsetzung das Verhalten bei doppelten Requests anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

