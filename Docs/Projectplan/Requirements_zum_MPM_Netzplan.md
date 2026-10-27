# Anforderungen zum MPM-Netzplan
**Grundlage:** [Anforderungskatalog](RequirementsEngineering_Entwurf.md) und [MPM-Netzplan](MPM_Netzplan.drawio)

Der MPM-Netzplan beschreibt nur grobe Arbeitsschritte A–K. Die konkrete Umsetzung wird im Ticketing geplant. Die Knoten des Diagramms sehen vor, welche Teilbereiche des Projekt gelöst werden sollen.

| Vorgang | Inhaltliche Zuordnung | Vorgänger | Dauer (Arbeitstage) |
|---|---|---|---:|
| A | Anforderungen und technisches Konzept abstimmen | MS1 | 4 |
| B | Backend und SQLite-Grundlage aufbauen | A | 8 |
| C | Android-App und Kartenansicht aufbauen | A | 8 |
| D | API für Prüfung, Speicherung und Abruf umsetzen | B | 7 |
| E | Standorterfassung und Meldevorgang verbinden | C, D | 8 |
| F | Gemeinschaftliche Meldungen auf der Karte anzeigen | B, C | 6 |
| G | Doppelte und wiederholte Meldungen behandeln | E | 4 |
| H | Nahe Meldungen als Hotspots darstellen | E, F | 5 |
| I | Komponenten integrieren und den gesamten Ablauf prüfen | E, F, G, H | 7 |
| J | Bedienung, Fehlerbehandlung und Qualitätsziele prüfen | I | 8 |
| K | Dokumentation und Projektabschluss | J | 5 |