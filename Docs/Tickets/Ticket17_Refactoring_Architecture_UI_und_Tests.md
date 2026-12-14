**Reminder:** Create a separate branch for this ticket and open one merge request.

# Titel
Refactoring_Architecture_UI_und_Tests

# Produktversion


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
- Wichtig der bestehende Code soll sich an der ursprünglich definierten Architektur aus der Projektplanung halten. 
- Der bestehende Code wird mit dem Architekturentwurf abgeglichen. Abweichungen werden bewertet und entweder im Code korrigiert oder als begründete Entwurfsänderung in den Diagrammen nachgeführt.
- Oberfläche, Ablaufsteuerung und Datenzugriff werden hinsichtlich ihrer Zuständigkeiten geprüft und bei Bedarf klarer getrennt.
- Das fachliche Verhalten und der bestehende API-Vertrag bleiben beim Refactoring erhalten.
- Ungenutzter Code, unnötige Duplikate und überflüssige Abhängigkeiten werden entfernt. Benennungen und Formatierung werden vereinheitlicht.
- Die Benutzeroberfläche wird auf Verständlichkeit, Lesbarkeit und konsistente Bedienung geprüft. Festgestellte Schwächen werden gezielt verbessert.
- Geeignete Coneventions aus der SEITPM-Vorlesung werden angewendet. 
- Offene Prüfungen aus dem Ticket08-Protokoll werden durchgeführt oder mit vorhandenen Nachweisen abgeglichen. Dazu gehören leere Meldungslisten, Abruffehler, Wiederherstellung, langsame Antworten und Lebenszykluswechsel.
- Nach den Änderungen wird durch geeignete Regressionstests geprüft, ob Melden, Abrufen und Darstellen weiterhin funktionieren.

# Beobachtetes Verhalten
- Vor Beginn werden Produktversion, festgestellte Architekturabweichungen, Codeprobleme und Schwächen der Oberfläche festgehalten.
- Durchgeführte Änderungen sowie Ergebnisse der anschließenden Prüfungen werden im Ticketprotokoll dokumentiert.

# Zusammenfassung

