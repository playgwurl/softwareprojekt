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
- Das Backend nimmt Standortmeldungen innerhalb der Magdeburger Stadtgrenze an. Nach erfolgreicher Übermittlung erscheint die gespeicherte Position beim nächsten Abruf als roter Punkt.
- Der Netzwerkabruf blockiert Verschieben und Zoomen der Karte nicht. 

# Beobachtetes Verhalten
- Auf dem Ausgangsstand `c6a55e1` waren Karte und Abruf-API bereits vorhanden. Die App lud die Meldungen noch nicht für die Karte.
- Eine übermittelte GPS-Position innerhalb Magdeburgs wurde im Backend gespeichert und erschien beim nächsten Öffnen der Karte als roter Punkt an den gespeicherten Koordinaten. Eine simulierte Position außerhalb Magdeburgs wurde mit HTTP 422 abgelehnt und nicht gespeichert.
- Verschieben, Zoomen und manuelles Aktualisieren sind im [Testprotokoll](../TicketDocumentary/Ticket08_Protokoll.md) dokumentiert. Beim Aktualisieren bleiben Kartenausschnitt und Zoom erhalten.

# Zusammenfassung
- Die Grundfunktion ist erfüllt. Die App lädt gespeicherte Meldungen beim Öffnen und beim Aktualisieren im Hintergrund und zeigt sie als rote Punkte. Neue Meldungen werden nur innerhalb der Magdeburger Stadtgrenze gespeichert. Die Stadtgrenzenprüfung greift beim Speichern.
- Die ausstehenden Prüfungen zur leeren Liste, zur Fehlerbehandlung und Wiederherstellung sowie zur Bedienbarkeit bei langsamem Abruf werden in [Ticket17 – Refactoring & Tests (RundT)](Ticket17_Refactoring_und_Tests.md) weitergeführt. Dort werden auch die Backend-Abrufdauer und die Reaktion der Kartenoberfläche geprüft.
