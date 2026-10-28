**Reminder:** Create a separate branch for this ticket (for example, `Meldung_Ticket07`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Standort einmalig erfassen und über den Meldebutton senden

# Produktversion

# MPM-Netzplan-Assignment
- **E:** Standorterfassung und Meldevorgang verbinden.

# Requirement
- **FA-03 bis FA-05:** Berechtigung behandeln, aktuellen Standort erfassen und Meldung auslösen.
- **FA-08:** Für jeden Meldevorgang eine technische ID erzeugen und bei Übertragungswiederholung beibehalten.
- **FA-11:** Eine Installations-ID für die spätere Radiusprüfung bereitstellen und bei Meldungen mitsenden.
- **NFA-03, NFA-05, NFA-08:** Ablehnung und Standortfehler beherrschen, keine Hintergrundortung und Funktion auf Testgeräten prüfen.

# Ausführungsumgebung
- Kotlin/Android mit Kartenansicht aus Ticket04 und Melde-API aus Ticket05.

# Systemressourcen
- Android-Emulator oder Testgerät mit simulierbarem Standort; lokal erreichbares Backend.

# Erwartetes Verhalten
- Erst nach Betätigung des Meldebuttons wird die Standortberechtigung angefragt und der aktuelle Standort einmalig erfasst.
- Bei Ablehnung oder fehlendem geeignetem Standort wird nichts gesendet; die Kartenansicht bleibt nutzbar.
- Vor der ersten Meldung erzeugt die App eine zufällige Installations-ID und speichert sie dauerhaft lokal. Bei weiteren Meldungen verwendet sie dieselbe Installations-ID; ein Benutzerprofil ist nicht erforderlich.
- Bei geeignetem Standort sendet die App Koordinaten, Installations-ID und eine neue technische Meldungs-ID an die API. Wiederholungsversuche desselben Vorgangs verwenden dieselbe Meldungs-ID und denselben Inhalt einschließlich der Installations-ID.
- Es gibt keine Hintergrundortung und keine Bewegungsprofile. Anzeige von Übertragungsstatus und Fehlern wird in Ticket13 vervollständigt.

# Beobachtetes Verhalten
- Vor Umsetzung den Stand der Standort- und Meldefunktion anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

