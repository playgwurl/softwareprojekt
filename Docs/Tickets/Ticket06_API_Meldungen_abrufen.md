**Reminder:** Create a separate branch for this ticket (for example, `AbrufAPI_Ticket06`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Gespeicherte Parkplatzmeldungen über die API bereitstellen

# Produktversion

[f9cc4ac](https://github.com/playgwurl/softwareprojekt/commit/f9cc4ac99aec4162123d95f56d2ed82edd83efc8)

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

- Vor der Umsetzung waren das SQLite-Datenmodell und ein Repository vorhanden.
  Das Repository konnte Meldungen nach Installations-ID abrufen.
  Ein Endpunkt zum Abrufen aller Meldungen war noch nicht vorhanden.

# Zusammenfassung

- Der Endpunkt `GET /api/meldungen` stellt gespeicherte Meldungen bereit.
  Die Antwort enthält Meldungs-ID, Koordinaten und Zeitstempel; die
  Installations-ID wird nicht ausgegeben. Eine leere Datenbank liefert
  `200 OK` mit `[]`. Bei einem Fehler beim Abruf wird eine definierte
  `500`-Fehlerantwort zurückgegeben. Neue Meldungen erscheinen beim
  nächsten Abruf.
- Der Solution-Build war erfolgreich. Alle 12 automatisierten Tests
  waren erfolgreich, darunter sechs neue Repository- und API-Tests
  für Ticket06. Ein manueller Abruf mit einer leeren temporären
  Datenbank lieferte `200 OK` und `[]`. Die Ergebnisse stehen in
  [Ticket06 – Tests](../TicketDocumentary/Ticket06_Tests.md).
