# Ticket11 – Aufbauprotokoll

Diese Doku hält die Umsetzung von [Ticket11](../Tickets/Ticket11_Hotspots.md) fest. Die Prüfungen stehen in [Ticket11_Tests.md](Ticket11_Tests.md).

## Technischer Stand

Stand: 13.12.2026, Arbeitsbranch `Ticket11_Hotspots`. Grundlage war die Kartenansicht aus Ticket08 mit einer GeoJsonSource und roten Meldungspunkten. Darauf aufbauend haben wir die Gruppierung naher Meldungen ergänzt.

## Technische Entscheidung / Präsentationsnotiz

- Vorlage: [MapLibre – Circle Layer (with Clustering)](https://maplibre.org/maplibre-native/android/examples/styling/circle-layer/). Das Beispiel haben wir an unsere vorhandenen API-Daten angepasst.
- Die Gruppierung erfolgt direkt in der Android-App durch MapLibre. Eine Backend-Anpassung war dafür nicht nötig.
- Der Clusterradius beträgt 50 Bildschirmpixel, die maximale Cluster-Zoomstufe ist 14. Der geografische Abstand hängt deshalb von der Zoomstufe ab. Ab Zoomstufe 15 werden Einzelmeldungen dargestellt.
- Türkise Kreise zeigen Gruppen mit ihrer Meldungsanzahl. Einzelmeldungen bleiben rote Punkte.
- Die Anzahl bezieht sich auf Nutzermeldungen, nicht auf freie Stellplätze oder geprüfte Parkberechtigung (FA-09, NFA-07).

## Schrittweise Umsetzung

| Schritt | Zweck | Stand |
|---|---|---|
| GeoJsonOptions ergänzen und Clustering aktivieren | Nahe Meldungen abhängig von der Zoomstufe bündeln. | Umgesetzt und im Emulator geprüft. |
| Einzelpunkte filtern und Clusterkreise ergänzen | Einzelmeldungen und Gruppen unterschiedlich darstellen. | Umgesetzt; rote Einzelpunkte und türkise Cluster sichtbar. |
| SymbolLayer für die Anzahl ergänzen | Anzahl der enthaltenen Meldungen anzeigen. | Umgesetzt; Schrift ausdrücklich auf `Noto Sans Regular` gesetzt. |
| Hinweistext kürzen und statusBarsPadding ergänzen | Bedeutung erklären und Überlagerung mit der Statusleiste vermeiden. | Umgesetzt und sichtbar geprüft. |
| Kartendaten über den bestehenden Abruf aktualisieren | Cluster nach zusätzlichen Meldungen neu berechnen. | Nach Aktualisieren erfolgreich geprüft. |

## Ergebnis

Nahe Meldungen werden jetzt als erkennbare Hotspots mit Anzahl dargestellt. Am Hassel haben wir zunächst einen Cluster mit fünf Meldungen geprüft. Beim Hineinzoomen löst sich die Gruppe in rote Einzelpunkte auf; beim Herauszoomen wird sie wieder zusammengefasst. Meldungen mit identischen Koordinaten können sich als Einzelpunkte weiterhin überdecken.

Nach zusätzlichen Meldungen und erneutem Aktualisieren wurden insgesamt neun Meldungen geladen. Auch die Zahl im Cluster hat sich geändert. Mit einer separaten temporären Datenbank haben wir außerdem geprüft, dass bei einer leeren Liste alle Meldungspunkte verschwinden und eine einzelne Meldung als roter Punkt ohne Clusterzahl erscheint.

Während der Umsetzung konnte die Standardschrift für die Anzahl nicht geladen werden (HTTP 404). Mit der ausdrücklichen Angabe von `Noto Sans Regular` funktioniert die Beschriftung. Die Anzeige beschreibt eine Häufung von Meldungen und macht keine Aussage über aktuell freie Stellplätze oder Parkberechtigung. Die manuellen Kernprüfungen für Ticket11 sind abgeschlossen.
