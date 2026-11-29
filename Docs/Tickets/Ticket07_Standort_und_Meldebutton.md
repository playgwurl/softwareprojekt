**Reminder:** Create a separate branch for this ticket (for example, `Meldung_Ticket07`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Standort einmalig erfassen und über den Meldebutton senden

# Produktversion
- Android-App `1.0` (`versionCode 1`), Arbeitsbranch `Ticket07_Meldungen`, Dokumentationsstand 28.11.2026. Genaue Commit-ID des getesteten Builds nicht erfasst.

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
- Ausgangsstand: Kartenansicht und Meldebutton waren vorhanden; Standortabfrage und API-Anbindung fehlten.
- Aktueller Stand: Berechtigungsbehandlung, einmalige Standortabfrage mit Timeout und Qualitätsprüfung, lokal gespeicherte Installations-ID, neue Meldungs-ID pro Vorgang, Speicherung offener Meldungen und JSON-POST sind implementiert.
- Am 28.11.2026 um 20:08:58 Uhr zeigt der Nutzerinnen-Screenshot auf Pixel 10a / Android 17 / API 37.0 „Parkmöglichkeit erfolgreich gemeldet“. IDs, konkrete HTTP-Antwort und Datenbankeintrag wurden nicht separat protokolliert.

# Zusammenfassung
- Normaler Meldeablauf implementiert und Erfolgsanzeige im Emulator bestätigt. Vollständige Testabnahme noch offen, insbesondere Fehlerfälle und unveränderte Wiederholung nach App-Neustart.
- Lokaler Debug-Test über HTTP; späterer Betrieb über HTTPS vorgesehen. Duplikatbehandlung mit Ticket09, vollständige Fehleranzeige mit Ticket13 abstimmen.
- Umsetzung und einfache Begriffserklärungen: [Aufbauprotokoll](../TicketDocumentary/Ticket07_Protokoll.md).
- Nachweise und offene Prüffälle: [Testprotokoll](../TicketDocumentary/Ticket07_Tests.md).

