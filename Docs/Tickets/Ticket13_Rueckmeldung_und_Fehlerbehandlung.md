**Reminder:** Create a separate branch for this ticket (for example, `FehlerUI_Ticket13`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Übertragungsstatus und Fehler in der Android-App verständlich behandeln

# Produktversion

# MPM-Netzplan-Assignment
- **J:** Bedienung, Fehlerbehandlung und Qualitätsziele prüfen.

# Requirement
- **FA-10:** Übertragung, Erfolg und Fehler anzeigen; Wiederholung bei Fehler ermöglichen.
- **FA-03, FA-04:** Berechtigungs- und Standortfehler verständlich behandeln.
- **NFA-01, NFA-03:** Einfache Bedienung und Wiederaufnahme ohne App-Neustart.

# Ausführungsumgebung
- Kotlin/Android-App mit Melde- und Abrufablauf aus Tickets07, 08 und 12.

# Systemressourcen
- Emulator oder Testgerät; simulierbare Offlineverbindung, Berechtigungsablehnung und Backend-Fehler.

# Erwartetes Verhalten
- Die App zeigt während einer Meldung einen laufenden Zustand und nach bestätigter Speicherung einen Erfolg an.
- Bei Standort-, Berechtigungs-, Netzwerk- oder Serverfehler erscheint eine verständliche Rückmeldung; die App stürzt nicht ab und die Karte bleibt nutzbar.
- Nach Behebung eines Standort-, Berechtigungs-, Netzwerk- oder Serverfehlers kann der Nutzer ohne App-Neustart erneut versuchen. Bei einem unklaren Übertragungsergebnis bleibt der Request desselben Meldevorgangs einschließlich Meldungs-ID und Inhalt unverändert, damit keine zweite Meldung entsteht.
- Fachliche Ablehnungen (etwa außerhalb des Stadtgebiets oder innerhalb des Sperrradius) werden als solche angezeigt. Ein unveränderter Retry derselben abgelehnten Meldung wird nicht als Lösung angeboten; ein korrigierter Standort ist ein neuer Meldevorgang mit neuer Meldungs-ID.
- Die genannten Fehlerpfade sind auf einem Emulator oder Testgerät reproduzierbar geprüft.

# Beobachtetes Verhalten
- Vor Umsetzung die vorhandenen Status- und Fehlermeldungen anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

