**Reminder:** Create a separate branch for this ticket (for example, `Marker_Ticket08`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Gemeinschaftliche Meldungen als Marker auf der Karte anzeigen

# Produktversion
c6a55e1

# MPM-Netzplan-Assignment
- **F:** Gemeinschaftliche Meldungen auf der Karte anzeigen.

# Requirement
- **FA-02:** Meldungen aller Nutzer auf der Karte sichtbar machen, auch ohne eigene Meldung.
- **NFA-02:** Abruf ohne Blockieren der Oberfläche ausführen.

# Ausführungsumgebung
- Kotlin/Android-Kartenansicht aus Ticket04 und Abruf-API aus Ticket06.

# Systemressourcen
- Android-Emulator oder Testgerät; lokal erreichbares Backend mit Testmeldungen.

# Erwartetes Verhalten
- Beim Öffnen oder Aktualisieren der Karte ruft die App Meldungen ab und setzt Marker an den gelieferten Koordinaten.
- Marker anderer Nutzer sind sichtbar, bevor der eigene Nutzer etwas meldet. Eine leere Datenbank führt zu einer nutzbaren Karte ohne Marker.
- Der Netzwerkabruf blockiert Verschieben und Zoomen der Karte nicht. Nahe Marker zu Hotspots zusammenzufassen ist Aufgabe von Ticket11.

# Beobachtetes Verhalten
- Vor Umsetzung den Stand des Kartenabrufs anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

