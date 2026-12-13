# Ticket11 – Aufbauprotokoll

Diese Doku hält die schrittweise Umsetzung von [Ticket11](../Tickets/Ticket11_Hotspots.md) fest. Prüfungen stehen in [Ticket11_Tests.md](Ticket11_Tests.md).

## Technischer Stand

Stand: 13.12.2026. Die bestehende Kartenansicht verwendet eine GeoJsonSource und einen CircleLayer für einzelne rote Meldungspunkte. Die vorherigen Clustering-Änderungen wurden von der Nutzerin entfernt. Die erneute Implementierung erfolgt angeleitet; Codeänderungen nimmt die Nutzerin vor.

## Technische Entscheidung / Präsentationsnotiz

- Vorlage: [MapLibre – Circle Layer (with Clustering)](https://maplibre.org/maplibre-native/android/examples/styling/circle-layer/).
- Geplant: Gruppierung in der Android-App durch MapLibre, ohne Backend-Anpassung.
- Gruppierungsregel: Radius 50 Bildschirmpixel, maximale Cluster-Zoomstufe 14. Der geografische Abstand hängt von der Zoomstufe ab; es handelt sich nicht um einen festen Meterabstand. Ab Zoomstufe 15 werden Einzelmeldungen dargestellt.
- Geplant: eigene Kreise für Cluster und Beschriftung mit der Meldungsanzahl. Einzelmeldungen bleiben sichtbar.
- Die Anzahl bezeichnet Nutzermeldungen, keine freien Stellplätze oder geprüfte Parkberechtigung (FA-09, NFA-07).

## Schrittweise Umsetzung

| Schritt | Zweck | Stand |
|---|---|---|
| GeoJsonOptions importieren und Quelle konfigurieren | MapLibre berechnet Cluster aus den bestehenden Meldungspunkten. | Im Quelltext geprüft: Import und Clusteroptionen sind übernommen; Build noch offen. |
| Einzelpunkte filtern, Clusterkreise und Anzahl ergänzen | Gruppen von Einzelmeldungen unterscheiden und Anzahl sichtbar machen. | Im Quelltext vorhanden. Tippfehler `count.setProperties` statt `counts.setProperties` entdeckt; Korrektur angeleitet, Build offen. |
| Bedeutung in der Oberfläche erläutern | Fehlinterpretation als freie Stellplätze vermeiden. | Legendentext zur manuellen Übernahme bereitgestellt. |

## Ergebnis und verbleibende Abnahme

Die Umsetzung wurde neu begonnen. Build und Emulatorprüfungen stehen aus. Die Dokumentation wird mit den bestätigten Schritten fortgeschrieben.

## Anpassung der Oberfläche

Der Screenshot zeigt eine zu umfangreiche Legende im Bereich der Statusleiste. Angeleitet: Legende auf „Zahl = Meldungen, keine freien Plätze.“ kürzen und die obere Infobox mit `statusBarsPadding()` unterhalb der Statusleiste platzieren. Umsetzung noch zu bestätigen. Der sichtbare Abruffehler muss vor der Clusterprüfung behoben werden.

## Testdaten vorbereiten

Zum manuellen Anlegen über die lokale POST-API wurde ein Python-Befehl bereitgestellt: drei nahe Punkte bei (52.12050, 11.62760), (52.12055, 11.62765), (52.12060, 11.62770) sowie ein entfernter Einzelpunkt bei (52.13050, 11.64760). Jede Meldung erhält eine neue UUID; eine gemeinsame Testinstallations-ID wird je Lauf erzeugt. Ausführung und Speicherung sind noch nicht bestätigt. Nur gegen eine lokale Testdatenbank ausführen. Wiederholte Ausführung erzeugt zusätzliche Meldungen.

## Bestätigter Datenbestand

Die geteilte GET-Antwort enthält alle vier neuen Testmeldungen und zwei ältere Meldungen am gleichen Teststandort. Für die visuelle Prüfung ist deshalb bei Zoom 14 eine Clusteranzahl von 5 statt 3 zu erwarten, zusätzlich zur entfernten Einzelmeldung. API-Nachweis siehe Testprotokoll.

## Schriftkorrektur und sichtbares Ergebnis

Der Emulator meldete HTTP 404 beim Laden des Standardschriftstapels `Open Sans Regular,Arial Unicode MS Regular` für die Clusterbeschriftung. Im SymbolLayer wurde deshalb explizit `PropertyFactory.textFont(arrayOf("Noto Sans Regular"))` ergänzt. Nach dieser Änderung bestätigt die Nutzerin, dass die Anzeige funktioniert. Clustering bleibt aktiviert. Die Korrektur betrifft die Schrift der Anzahl, nicht die Koordinaten oder die Gruppierungsregel. Ob fehlende Kreise zuvor ebenfalls durch den Schriftfehler bedingt waren, wurde nicht separat nachgewiesen.

## Bestätigter Funktionsstand

Die Nutzerin bestätigt den Cluster mit Anzahl 5 am Hassel, dessen Auflösen beim Hineinzoomen und die erneute Bündelung beim Herauszoomen. Die Prüfung einer zusätzlichen Meldung mit Änderung der Anzahl steht noch aus. Details und Nachweisart sind im Testprotokoll festgehalten.

## Bestätigte Aktualisierung

Nach zusätzlichen Meldungen und erneutem Abruf bestätigt die Nutzerin sowohl die Gesamtzahl von 9 geladenen Meldungen als auch eine Änderung der Clusterzahl. Die Neuberechnung nach Datenänderung ist damit durch Nutzerrückmeldung bestätigt. Ein isolierter Einzelmeldungs- und Leerdatentest bleiben gemäß Testprotokoll offen.

## Abschlussstand – 13.12.2026

Die manuellen Kernprüfungen sind durch Nutzerrückmeldungen bestätigt: Einzelmeldung, Gruppierung mit Anzahl, Auflösen und erneutes Bündeln beim Zoomen, Änderung nach zusätzlichen Meldungen und Entfernen der Punkte bei leerem Datenbestand. Die isolierten Restprüfungen erfolgten laut Bestätigung nach Anleitung mit separater temporärer Datenbank. Frühere Offen-Vermerke bleiben als Verlauf bestehen; maßgeblich ist der aktuelle Abnahmestand im Testprotokoll. Kein separater automatisierter Build-/Testlauf durch den Assistenten.

Für den normalen Betrieb das temporäre Backend stoppen und mit `dotnet run --project Backend --launch-profile http` starten; dadurch wird wieder der konfigurierte normale Datenbankpfad verwendet. Debug-Anzeige der geladenen Anzahl gegebenenfalls entfernen. Commit und Merge Request stehen noch aus.
