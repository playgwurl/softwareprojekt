**Reminder:** Create a separate branch for this ticket (for example, `Meldegrenze_Ticket10`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Sinnvolle neue Meldungen zulassen und Wiederholungen am selben Ort begrenzen

# Produktversion

# MPM-Netzplan-Assignment
- **G:** Doppelte und wiederholte Meldungen behandeln.

# Requirement
- **FA-11:** Wiederholtes Drücken und geringfügige Standortänderungen begrenzen, mehrere sinnvolle Meldungen aber zulassen.
- **NFA-05:** Dabei keine Bewegungsprofile oder Hintergrundortung einführen.

# Ausführungsumgebung
- Melde-API, SQLite und Android-Meldeablauf aus Tickets05, 07 und 09.

# Systemressourcen
- Emulator mit simulierbaren nahen und entfernten Positionen; Backend mit Testdatenbank.

# Erwartetes Verhalten
- Eine konkrete Regel für Abstand, gegebenenfalls Zeit und Wiedererkennung wird vor der Implementierung im Ticket dokumentiert; sie benötigt keine Benutzerprofile.
- Mehrfaches Betätigen des Buttons oder nur geringfügig verschobene Meldungen erzeugen nicht beliebig viele neue Einträge.
- Eine ausreichend entfernte, sinnvolle neue Parkmöglichkeit kann erneut gemeldet werden.
- Tests decken wiederholtes Drücken, nahe Positionen und eine klar entfernte Position ab. Die Regel zur technischen ID aus FA-08 bleibt davon getrennt.

# Beobachtetes Verhalten
- Vor Umsetzung das aktuelle Verhalten bei wiederholten Meldeversuchen anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

