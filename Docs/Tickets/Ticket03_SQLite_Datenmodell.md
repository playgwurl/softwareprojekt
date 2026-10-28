**Reminder:** Create a separate branch for this ticket (for example, `Datenmodell_Ticket03`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
SQLite-Datenmodell für Parkplatzmeldungen anlegen

# Produktversion

# MPM-Netzplan-Assignment
- **B:** Backend und SQLite-Grundlage aufbauen.

# Requirement
- **FA-07:** Meldungen mit Position und Zeitstempel dauerhaft speichern.
- **FA-08:** Eindeutigkeit der technischen Meldungs-ID im Datenmodell vorbereiten.
- **FA-11:** Die Installations-ID zu jeder Meldung speichern, damit das Backend vorhandene Meldepunkte derselben Installation für die Radiusprüfung finden kann.
- **NFA-04, NFA-06, NFA-09:** Datenbeständigkeit, sichere Konfiguration und getrennter Datenzugriff.

# Ausführungsumgebung
- C#/ASP.NET Core mit SQLite; konkrete SDK- und Paketversionen bei Bearbeitung eintragen.

# Systemressourcen
- Lokale, dauerhaft gespeicherte SQLite-Datei; Zugriff nur über das Backend.

# Erwartetes Verhalten
- Das Backend kann ein dokumentiertes Datenbankschema für Meldungs-ID, Installations-ID, Koordinaten und Zeitstempel anlegen und verwenden.
- Die Meldungs-ID ist eindeutig. Mehrere Meldungen dürfen dieselbe Installations-ID tragen; das Schema benötigt keine Benutzerprofile.
- Gespeicherte Meldepunkte einer Installations-ID können für die Radiusprüfung aus Ticket10 abgerufen werden. Der Radius selbst muss nicht in der Datenbank gespeichert werden.
- Ein gespeicherter Testdatensatz bleibt nach einem Backend-Neustart in der SQLite-Datei erhalten. Die Datei wird beim Start nicht zurückgesetzt.
- Datenbankpfad und Einrichtung sind konfigurierbar; lokale Datenbankdateien und Geheimnisse werden nicht ins Repository aufgenommen.

# Beobachtetes Verhalten
- Vor Umsetzung den vorhandenen Datenbankstand anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

