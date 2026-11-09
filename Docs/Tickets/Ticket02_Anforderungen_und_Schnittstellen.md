**Reminder:** Create a separate branch for this ticket (for example, `Konzept_Ticket02`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Anforderungen und Schnittstellen für die Umsetzung abstimmen

# Produktversion

- Dokumentationsstand: 04.11.2026, Branch `Konzept_Ticket02`.
- Git-Ausgangsstand dieses Abschlussabgleichs: `8cade21`; die Abschlussänderungen sind darin noch nicht enthalten.

# MPM-Netzplan-Assignment
- **A:** Anforderungen und technisches Konzept abstimmen.

# Requirement
- **FA-05 bis FA-08:** Meldevorgang, Prüfung, Speicherung und technische Meldungs-ID als Schnittstelle beschreiben.
- **NFA-09:** Verantwortlichkeiten von Android-App, Backend und Datenbank sowie zentrale Entscheidungen dokumentieren.

# Ausführungsumgebung
- Bestehende Requirements-, Architektur- und MPM-Dokumentation; geplante Technologien Kotlin/Android, ASP.NET Core und SQLite.

# Systemressourcen
- Keine besonderen Laufzeitressourcen; Abstimmung im Projektteam.

# Erwartetes Verhalten
- Für das Senden und Abrufen von Meldungen sind Request, Response, Pflichtfelder, Fehlerfälle und Zuständigkeiten der drei Schichten nachvollziehbar beschrieben.
- Es ist festgehalten, dass der Client eine technische Meldungs-ID und Koordinaten sendet und das Backend einen Zeitstempel speichert; Benutzerprofile werden nicht vorausgesetzt.
- Offene Entscheidungen, insbesondere die Regel gegen wiederholte Meldungen und die zu testenden Android-Versionen, sind kenntlich und den späteren Tickets zugeordnet.
- Die Dokumentation stimmt mit dem Anforderungskatalog und dem Architekturdiagramm überein.

# Beobachtetes Verhalten

- Beim Abschlussabgleich waren Request, Response, Pflichtfelder, Datenformate,
  Erfolgs- und Fehlerfälle sowie Zuständigkeiten in der Schnittstellendokumentation beschrieben.
- FA-06 enthielt bisher nur die Prüfung vollständiger Daten und gültiger Koordinaten.
  Die abgestimmte Beschränkung auf die offizielle Stadtgrenze wurde nun ergänzt.
- Es wurden keine fachlichen API-Endpunkte implementiert oder Laufzeittests durchgeführt.

# Zusammenfassung

Die Konzeption ist in [Ticket02 – Anforderungen und Schnittstellen](../TicketDocumentary/Ticket02_Schnittstellen.md) dokumentiert:

- `POST /api/meldungen` erhält Meldungs-ID, Installations-ID und Koordinaten.
  Das Backend prüft die Angaben und ergänzt den UTC-Zeitstempel.
- Neue Speicherung wird mit `201 Created`, erneutes Senden desselben bereits
  gespeicherten Inhalts mit `200 OK` bestätigt. Dabei entsteht kein weiterer Datensatz.
- Fehlerantworten verwenden die einheitlichen JSON-Felder `fehlercode` und
  `nachricht` mit den vereinbarten Statuscodes `400`, `422`, `409` und `500`.
- `GET /api/meldungen` liefert Meldungs-ID, Koordinaten und Zeitstempel, jedoch
  keine Installations-ID. Ohne Meldungen wird `200 OK` mit `[]` geliefert.
- Nur das Backend greift auf SQLite zu. Benutzerprofile sind nicht erforderlich.
- FA-06, Schnittstellendokumentation und Meldediagramm enthalten dieselbe
  Stadtgebietsregel: offizielle Stadtgrenze Magdeburgs einschließlich aller Stadtteile.

Offene Entscheidungen bleiben zugeordnet: Grenzdatenquelle, Datenstand und
Grenzpunkte zu Ticket05; Sperrradius zu Ticket10; Android-Versionen und Testgeräte
zu Tickets04/15. Datenbankschema, Fehlerdarstellung und Hotspot-Regel werden in
Tickets03, 13 und 11 konkretisiert. Die technische Umsetzung und die vorgemerkten
Laufzeitprüfungen erfolgen in den jeweiligen Folgetickets.

