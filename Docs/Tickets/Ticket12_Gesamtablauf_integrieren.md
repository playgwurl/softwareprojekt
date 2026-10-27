**Reminder:** Create a separate branch for this ticket (for example, `Integration_Ticket12`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Android-App, API und SQLite zu einem durchgängigen Meldeablauf integrieren

# Produktversion

# MPM-Netzplan-Assignment
- **I:** Komponenten integrieren und den gesamten Ablauf prüfen.

# Requirement
- **FA-02, FA-05, FA-07:** Melden, dauerhaft speichern und gemeinschaftlich anzeigen.
- **FA-08, FA-09, FA-11:** Doppelerkennung, Wiederholungsregel und Hotspots im Gesamtablauf berücksichtigen.
- **NFA-04:** Persistenz über Neustarts hinweg prüfen.

# Ausführungsumgebung
- Android-App, ASP.NET-Core-API und SQLite aus den vorangehenden Umsetzungstickets.

# Systemressourcen
- Mindestens ein Android-Emulator oder Testgerät und lokal gestartetes Backend; für den Gemeinschaftseffekt zwei getrennte App-Installationen oder gleichwertige Testläufe.

# Erwartetes Verhalten
- Eine auf Android ausgelöste Testmeldung wird über die API in SQLite gespeichert und anschließend in der Karte wieder abgerufen.
- Eine zweite App-Instanz kann die Meldung sehen, ohne selbst etwas gemeldet zu haben.
- Nach Neustart von Backend und App bleibt die gespeicherte Meldung sichtbar; doppelte Übertragung und Hotspot-Darstellung funktionieren im integrierten Ablauf.
- Integrationsschritte und Ergebnisse sind reproduzierbar dokumentiert; gefundene Fehler werden in passenden Tickets erfasst.

# Beobachtetes Verhalten
- Vor Integration den Stand der drei Komponenten anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

