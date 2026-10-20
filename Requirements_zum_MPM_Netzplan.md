# Anforderungen zum MPM-Netzplan
**Grundlage:** [Anforderungskatalog](RequirementsEngineering_Entwurf.md) und [MPM-Netzplan](MPM_Netzplan.drawio)

Der MPM-Netzplan beschreibt grobe Arbeitsschritte A–K. Die konkrete Umsetzung wird in den Backlog-Einträgen geplant. Da die Knoten im Diagramm keine Vorgangsnamen enthalten, ist die folgende inhaltliche Zuordnung ein Vorschlag; IDs, Reihenfolge und Abhängigkeiten stammen aus dem Diagramm.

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

## Funktionale Anforderungen

| ID | Anforderung | Bezug zum MPM-Plan |
|---|---|---|
| FA-01 | Verschiebbare und zoombare Karte von Magdeburg anzeigen. | C, I |
| FA-02 | Meldungen aller Nutzer abrufen und auf der Karte zeigen, auch ohne eigene Meldung. | D, F, I |
| FA-03 | Standortberechtigung vor der Erfassung behandeln; Karte bleibt bei Ablehnung nutzbar. | E, J |
| FA-04 | Standort nur bei einer aktiv ausgelösten Meldung einmalig erfassen; ohne geeigneten Standort nichts senden. | E, J |
| FA-05 | Kostenlose Parkmöglichkeit über einen Button am erfassten Standort melden. | E, I |
| FA-06 | Vollständigkeit und Koordinaten im Backend prüfen; ungültige Meldungen ablehnen. | D, I |
| FA-07 | Gültige Meldungen mit Position und Zeitstempel zentral speichern und zum Abruf bereitstellen. | B, D, I |
| FA-08 | Pro Meldevorgang eine stabile technische ID verwenden; dasselbe Ereignis höchstens einmal speichern. | E, G, I |
| FA-09 | Räumlich nahe Meldungen zusammenfassen und ihre Anzahl sichtbar machen. | H, I |
| FA-10 | Übertragung, Erfolg und Fehler anzeigen; erneuten Versuch bei Fehler ermöglichen. | E, J |
| FA-11 | Mehrere sinnvolle Meldungen zulassen, unbegrenzte Wiederholungen am selben Ort verhindern. | G, J |

## Nichtfunktionale Anforderungen

| ID | Anforderung | Bezug zum MPM-Plan |
|---|---|---|
| NFA-01 | Karte und Meldebutton direkt auf der Hauptansicht erreichbar machen. | C, J |
| NFA-02 | Oberfläche bei Netzwerkzugriffen bedienbar halten; vorläufiges Ziel: Abruf und Speicherung in jeweils höchstens 2 Sekunden bei stabiler Verbindung. | D, I, J |
| NFA-03 | Offlinebetrieb, verweigerte Berechtigung und Serverfehler ohne Absturz behandeln; Nutzung danach ohne Neustart fortsetzen. | E, J |
| NFA-04 | Erfolgreich gespeicherte Meldungen über App- und Backend-Neustarts hinweg erhalten; Erfolg erst nach Speicherung bestätigen. | B, D, I, J |
| NFA-05 | Standort nur für aktiv ausgelöste Meldungen erfassen; keine Hintergrundortung oder Bewegungsprofile. | E, J |
| NFA-06 | Kommunikation verschlüsseln; Datenbankzugänge und private Schlüssel nicht in App-Code oder Repository ablegen. | B, D, J |
| NFA-07 | Hotspots als Häufung von Meldungen kennzeichnen, ohne freie Plätze oder Parkberechtigung zu garantieren. | H, J |
| NFA-08 | Kartenansicht, Standorterfassung und Melden auf den vereinbarten Android-Versionen und Testgeräten funktionsfähig halten. | C, E, J |
| NFA-09 | Oberfläche, Fachlogik und Datenzugriff trennen; Einrichtung, Schnittstellen und Entscheidungen dokumentieren. | A, B, C, D, K |

**Noch festzulegen:** Die konkrete Regel zu Mindestabstand, Zeit und Wiedererkennung für FA-11 sowie die Android-Testversionen für NFA-08. Der Katalog setzt keine Benutzerprofile, Bewertungen oder automatische Löschung von Meldungen voraus.
