**Reminder:** Create a separate branch for this ticket (for example, `Meldegrenze_Ticket10`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Sinnvolle neue Meldungen zulassen und Wiederholungen am selben Ort begrenzen

# Produktversion
- Ausgangsstand: `main` bei `ee543bc`.
- Implementierungsstand: `ReportRules_Ticket10` bei `24a3323`.

# MPM-Netzplan-Assignment
- **G:** Doppelte und wiederholte Meldungen behandeln.

# Requirement
- **FA-11:** Neue Meldungen derselben Installations-ID innerhalb eines festgelegten Radius um einen bereits gemeldeten Punkt ablehnen; weiter entfernte Meldungen und Meldungen anderer Installationen zulassen.
- **NFA-05:** Dabei keine Bewegungsprofile oder Hintergrundortung einführen.

# Ausführungsumgebung
- Android-App mit Meldebutton und Kartenansicht, dazu eine ASP.NET-Core-API mit SQLite.

# Systemressourcen
- Android-Gerät oder Emulator mit Standortdiensten und erreichbarem Backend.

# Erwartetes Verhalten
- Die App soll den aktuellen Standort erfassen, wenn jemand auf „kostenloser Parkplatz melden“ tippt.
- Eine neue Meldung derselben Installation soll am selben Ort und bis einschließlich der Sperrgrenze abgelehnt werden. Weiter entfernte Punkte innerhalb Magdeburgs sollen zulässig sein.
- Andere Installationen sollen am selben Ort melden können. Für das erneute Senden eines bereits übermittelten Meldevorgangs soll weiterhin FA-08 gelten.
- Der Sperrradius soll sich zentral im Backend konfigurieren lassen.

# Beobachtetes Verhalten
- Nach erfolgreichem Senden zeigt die App „Parkmöglichkeit erfolgreich gemeldet“. Nach „Aktualisieren“ erscheint die gespeicherte Position als roter Punkt auf der Karte.
- Am selben Ort und bis einschließlich der eingestellten 30 m weist die App eine neue Meldung derselben Installation mit „Meldung abgelehnt. HTTP-Status: 409“ zurück. Der vorhandene Punkt bleibt sichtbar. Ein weiter entfernter Punkt innerhalb Magdeburgs kann gemeldet werden.
- Melden zwei Installationen denselben Ort, speichert das Backend beide Meldungen. Auf der Karte liegen ihre Punkte übereinander.
- Der Sperrradius beträgt standardmäßig 30 m. Das Backend übernimmt Änderungen an `Reporting:RepeatRadiusMeters` beim Neustart.
- Der Sperrradius bleibt allerdings eine variable Instanz, welche an das Nutzerverhalten oder zu zwecken der Usability angepasst werden kann

# Präsentation
- Die Haversine-Formel mathematisch erklären, grafisch darstellen und anhand von `ReportDistance.InMeters` am Code zeigen. Das [Protokoll](../TicketDocumentary/Ticket10_Protokoll.md#wichtige-inputs-für-präsentation) enthält die einzelnen Präsentationspunkte.

# Zusammenfassung
- Die Standardtests in der App und die Backend-Grenzfalltests für Ticket 10 sind bestanden. Die Radiusregel funktioniert wie vorgesehen. Die Ergebnisse stehen im [Ticket-10-Protokoll](../TicketDocumentary/Ticket10_Protokoll.md).
