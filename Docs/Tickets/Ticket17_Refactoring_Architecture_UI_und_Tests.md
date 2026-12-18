**Reminder:** Create a separate branch for this ticket and open one merge request.

# Titel
Refactoring_Architecture_UI_und_Tests

# Produktversion
- `bd33104` auf `main` (PR #38).

# MPM-Netzplan-Assignment
- **J:** Bedienung, Fehlerbehandlung und Qualitätsziele prüfen.

# Requirement
- **FA-02:** Gemeinschaftliche Meldungen weiterhin korrekt darstellen.
- **NFA-01:** Eine einfache und verständliche Bedienung gewährleisten.
- **NFA-02, NFA-03:** Eine bedienbare Oberfläche während Netzwerkzugriffen und bei Fehlern sicherstellen.
- **NFA-09:** Verantwortlichkeiten klar trennen und Änderungen nachvollziehbar dokumentieren.


# Ausführungsumgebung
- Android-App, ASP.NET-Core-Backend und SQLite.

# Systemressourcen
- Android-Emulator oder Testgerät und eine isolierte Testdatenbank.

# Erwartetes Verhalten
- Infrastruktur-, Komponenten-, Klassen- und Sequenzdiagramme an den implementierten Stand anpassen.
- Abweichungen vom MS2-Entwurf pro Architekturabbildung begründen.
- Bestehendes App-Verhalten und API-Vertrag für die Abgabe beibehalten.

# Beobachtetes Verhalten
- Technische Infrastruktur, Komponenten und Klassendiagramme für Frontend und Backend aktualisiert.
- Sequenzdiagramme für UC1 bis UC5 an den implementierten Ablauf angepasst.
- Planung, Ist-Stand und Abweichungen in `Docs/Architecture/Refactoring_Notizen.md` festgehalten.
- Fünf PlantUML-Quellen auf Syntax und drei draw.io-Dateien auf XML-Struktur geprüft.
- App- und Backend-Code blieben unverändert. Die Laufzeittests sind in den Testprotokollen zu Ticket 12 und 14 dokumentiert.

# Zusammenfassung
- Architektur- und Dokuabgleich in PR #38 abgeschlossen.
- Offen bleiben der automatische Kartenabruf nach dem Melden (UC2) und die Anzeige der laufenden Übertragung (UC5).
- Für Folgetickets vorgesehen sind die Auslagerung des Sendeablaufs aus `MapScreen` und ausstehende Prüfungen aus dem Ticket08-Protokoll.
