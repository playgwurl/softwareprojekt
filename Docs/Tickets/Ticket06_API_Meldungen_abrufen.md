**Reminder:** Create a separate branch for this ticket (for example, `AbrufAPI_Ticket06`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Gespeicherte Parkplatzmeldungen über die API bereitstellen

# Produktversion

# MPM-Netzplan-Assignment
- **D:** API für Prüfung, Speicherung und Abruf umsetzen.

# Requirement
- **FA-02, FA-07:** Gemeinschaftliche Meldungen ohne eigene Meldung zum Abruf bereitstellen.
- **NFA-02, NFA-09:** Antwortzeit berücksichtigen und Datenzugriff getrennt halten.

# Ausführungsumgebung
- C#/ASP.NET Core mit SQLite und dem API-Vertrag aus Ticket02.

# Systemressourcen
- Lokal gestartetes Backend; SQLite-Datei mit Testmeldungen.

# Erwartetes Verhalten
- Ein Abruf-Endpunkt liefert gespeicherte Meldungen mit den für Kartenmarker benötigten Koordinaten in einem dokumentierten Format.
- Der Abruf funktioniert ohne vorherige eigene Parkplatzmeldung; bei leerer Datenbank kommt eine gültige leere Antwort zurück.
- Neue erfolgreich gespeicherte Testmeldungen erscheinen beim nächsten Abruf. Fehler werden als definierte API-Antwort zurückgegeben.

# Beobachtetes Verhalten
- Vor Umsetzung den Stand des Abruf-Endpunkts anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

