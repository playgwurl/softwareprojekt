**Reminder:** Create a separate branch for this ticket (for example, `FehlerUI_Ticket13`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Übertragungsstatus und Fehler in der Android-App verständlich behandeln

# Produktversion

[08bd258](https://github.com/playgwurl/softwareprojekt/commit/08bd2586fffeb7cd6b1633433b058b8d8a0cf073)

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

- Ausgangsstand: Commit `08bd258`.
- Bei der Codeprüfung des Ausgangsstands waren bereits eine Erfolgsmeldung und das Speichern einer ausstehenden Meldung für Wiederholungsversuche vorhanden. Fachliche Ablehnungen zeigten jedoch nur den HTTP-Status.
- Testumgebung: Android-Emulator API 37 und lokal laufendes Backend.

## Prüfungen nach der Umsetzung

- **Sendezustand:** Mit einer vorübergehenden Verzögerung wurde „Meldung wird gesendet …“ angezeigt. Der Button war währenddessen deaktiviert.
- **Erfolg:** Eine Meldung innerhalb Magdeburgs wurde bestätigt und nach Aktualisierung auf der Karte angezeigt.
- **Sperrradius:** Eine erneute Meldung in der Nähe wurde mit einem verständlichen Hinweis abgelehnt.
- **Außerhalb des Stadtgebiets:** Eine Meldung aus Berlin wurde mit dem Hinweis „Nur in Magdeburg melden. Bitte Standort prüfen.“ abgelehnt.
- **Netzwerkfehler:** Im Flugmodus wurde ein Übertragungsfehler angezeigt.
  Nach Wiederherstellung der Verbindung konnte die Meldung gesendet werden.
- **Berechtigung:** Bei verweigerter Standortberechtigung wurde ein Hinweis angezeigt. Nach erneuter Erlaubnis konnte die App wieder melden.
- **Standortdienst:** Bei ausgeschaltetem Standortdienst erschien „Bitte Standort einschalten“. Nach dem Einschalten konnte die App erneut eine Meldung versuchen.
- **Wiederholung ohne Berechtigung:** Eine offline ausstehende Meldung konnte nach Wiederherstellung der Verbindung auch bei entzogener Standortberechtigung gesendet werden. Meldungs-ID und Koordinaten stimmten mit der zuvor gespeicherten ausstehenden Meldung überein.
- **Unklare Bestätigung:** Eine offline ausstehende Meldung wurde mit denselben Daten direkt über die API gespeichert und anschließend in der App erneut gesendet. Die App zeigte Erfolg; der Abruf hat genau einen Datensatz mit dieser Meldungs-ID enthält.
- **Serverfehler:** Eine HTTP-500-Antwort wurde vorübergehend im Android-Code simuliert. Die App zeigte „Keine Bestätigung“ und behielt die Meldung. Nach Entfernen der Simulation und erneutem Start wurde sie erfolgreich gesendet. Eine tatsächliche HTTP-500-Antwort des Backends wurde dabei nicht geprüft.

# Zusammenfassung

Die App zeigt während des Sendens einen lesbaren Status und verhindert weitere Klicks. Bestätigte Meldungen und fachliche Ablehnungen werden verständlich angezeigt. Bei unklarer Übertragung bleibt die Meldung für einen Wiederholungsversuch erhalten; dafür wird kein neuer Standort benötigt.
Die dokumentierten Prüfungen wurden auf einem Android-Emulator durchgeführt.
Eine HTTP-500-Antwort wurde im App-Code simuliert. Ein Test mit einer echten
HTTP-500-Antwort und anschließender Wiederholung ohne App-Neustart steht noch aus.
