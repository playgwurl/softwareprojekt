**Reminder:** Create a separate branch for this ticket (for example, `Meldegrenze_Ticket10`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Sinnvolle neue Meldungen zulassen und Wiederholungen am selben Ort begrenzen

# Produktversion

# MPM-Netzplan-Assignment
- **G:** Doppelte und wiederholte Meldungen behandeln.

# Requirement
- **FA-11:** Neue Meldungen derselben Installations-ID innerhalb eines festgelegten Radius um einen bereits gemeldeten Punkt ablehnen; weiter entfernte Meldungen und Meldungen anderer Installationen zulassen.
- **NFA-05:** Dabei keine Bewegungsprofile oder Hintergrundortung einführen.

# Ausführungsumgebung
- Melde-API, SQLite und Android-Meldeablauf aus Tickets05, 07 und 09.

# Systemressourcen
- Emulator mit simulierbaren nahen und entfernten Positionen; Backend mit Testdatenbank.

# Erwartetes Verhalten
- Die App verwendet eine zufällig erzeugte, dauerhaft lokal gespeicherte Installations-ID. Ein Benutzerprofil ist nicht erforderlich.
- Bei einer neuen Meldungs-ID prüft das Backend den Abstand des neuen Meldepunkts zu gespeicherten Meldepunkten derselben Installations-ID. Liegt ein vorhandener Punkt innerhalb des festgelegten Radius, wird die neue Meldung abgelehnt.
- Überlappende Radien allein führen nicht zur Ablehnung: Liegt der neue Meldepunkt außerhalb des Radius um jeden vorhandenen Meldepunkt derselben Installation, wird die Meldung zugelassen.
- Meldungen anderer Installationen am selben Ort bleiben möglich. Die Prüfung bereits vorhandener Meldungs-IDs aus FA-08 bleibt davon getrennt.
- Der konkrete Radiuswert wird vor der Implementierung festgelegt und mit den Tests dokumentiert. Er soll variabel bleiben und an das Nutzerverhalten angepasst werden zu können. Sonst wird dieser an eine realistsche Abstände einzelner Parkplätze genormt. 
- Tests decken einen neuen Punkt innerhalb und außerhalb des Radius, überlappende Radien ohne Ablehnung sowie denselben Ort mit einer anderen Installations-ID ab.

# Beobachtetes Verhalten
- Vor Umsetzung das aktuelle Verhalten bei wiederholten Meldeversuchen anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Präsentation
- Die Haversine-Formel mathematisch erklären, grafisch darstellen und anhand von `ReportDistance.InMeters` am Code zeigen. Das [Protokoll](../TicketDocumentary/Ticket10_Protokoll.md#präsentation) enthält die einzelnen Präsentationspunkte.

# Zusammenfassung

