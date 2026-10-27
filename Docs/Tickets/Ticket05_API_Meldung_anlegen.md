**Reminder:** Create a separate branch for this ticket (for example, `MeldeAPI_Ticket05`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
API zum Prüfen und Speichern einer Parkplatzmeldung umsetzen

# Produktversion

# MPM-Netzplan-Assignment
- **D:** API für Prüfung, Speicherung und Abruf umsetzen.

# Requirement
- **FA-05 bis FA-07:** Meldung entgegennehmen, Eingaben prüfen und gültige Daten speichern.
- **NFA-04, NFA-06, NFA-09:** Erfolg erst nach Speicherung melden, verschlüsselte Kommunikation vorsehen und Datenzugriff kapseln.

# Ausführungsumgebung
- C#/ASP.NET Core und SQLite aus Ticket03; API-Vertrag aus Ticket02.

# Systemressourcen
- Lokal gestartetes Backend mit beschreibbarer SQLite-Datei; API-Testwerkzeug oder automatisierter Test.

# Erwartetes Verhalten
- Ein API-Endpunkt nimmt technische Meldungs-ID und Koordinaten an, prüft Pflichtfelder und gültige Koordinaten und lehnt ungültige Eingaben ohne Datenbankeintrag ab.
- Eine gültige Meldung wird mit serverseitigem Zeitstempel gespeichert; erst danach erhält der Client eine erfolgreiche Antwort.
- Antwortformat und Fehlerfälle entsprechen dem dokumentierten API-Vertrag. Die Konfiguration für verschlüsselte Kommunikation enthält keine Geheimnisse im Repository.
- Die Behandlung wiederholter Übertragungen derselben ID wird in Ticket09 vervollständigt.

# Beobachtetes Verhalten
- Vor Umsetzung den Stand des Melde-Endpunkts anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

