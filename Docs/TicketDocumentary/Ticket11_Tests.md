# Ticket11 – Tests der Hotspot-Darstellung

Referenz: [Ticket11](../Tickets/Ticket11_Hotspots.md), [Aufbauprotokoll](Ticket11_Protokoll.md). Stand: 13.12.2026.

## Testumgebung und Testdaten

Getestet in Android Studio auf macOS mit dem Emulator Pixel 10a, API 37.0, auf dem Arbeitsbranch `Ticket11_Hotspots`. Die App greift über `http://10.0.2.2:5244/api/meldungen` auf das lokale Backend zu. Die Prüfungen erfolgten manuell anhand der Anzeige in der App und der API-Antwort. Ein Commitstand wurde für diese Prüfung nicht separat festgehalten.

Über die POST-API haben wir drei nahe Meldungen bei `52.12050, 11.62760`, `52.12055, 11.62765` und `52.12060, 11.62770` sowie eine weiter entfernte Meldung bei `52.13050, 11.64760` angelegt. Zusammen mit zwei älteren Meldungen lagen zunächst sechs Meldungen vor, davon fünf direkt beieinander am Hassel. Für den Einzelmeldungs- und Leerdatentest wurde das Backend mit einer separaten temporären SQLite-Datenbank gestartet.

## Durchgeführte Prüfungen

| Fall | Durchführung | Beobachtetes Ergebnis | Status |
|---|---|---|---|
| T11-01 Einzelmeldung | In der separaten Datenbank genau eine Meldung anlegen und aktualisieren. | Ein roter Punkt ohne Clusterzahl erscheint. | Bestanden |
| T11-02 Gruppe | Die vorhandenen nahen Meldungen am Hassel bei Zoom 14 ansehen. | Ein Cluster mit Anzahl 5 erscheint. Der ursprünglich geplante isolierte Zweierfall wurde nicht separat ausgeführt. | Bestanden mit angepasstem Datenbestand |
| T11-03 Zusätzliche Meldungen | Weitere Meldungen senden und anschließend aktualisieren. | Die geladene Gesamtzahl steigt auf 9; auch die Clusterzahl ändert sich. Der genaue neue Wert im Kreis wurde nicht festgehalten. | Bestanden |
| T11-04 Hineinzoomen | In den Cluster hineinzoomen. | Der Cluster löst sich in rote Einzelpunkte auf. Identische Positionen können sich überdecken. | Bestanden |
| T11-05 Herauszoomen | Wieder aus dem Bereich herauszoomen. | Die Meldungen werden erneut als Cluster mit Anzahl dargestellt. | Bestanden |
| T11-06 Leere Liste | Backend mit neuer leerer Testdatenbank starten und in der App aktualisieren. | Meldungspunkte und Cluster verschwinden; die Basiskarte bleibt sichtbar. | Bestanden |
| T11-07 Bedeutung und Position des Hinweises | Hinweistext und dessen Position prüfen. | Der Hinweis enthält keine Zusage freier Plätze oder Parkberechtigung und liegt unterhalb der Statusleiste. | Bestanden |

## Fehler während der Prüfung

Die Clusterbeschriftung war zunächst nicht sichtbar. Im Emulator-Log erschien HTTP 404 für den Standardschriftstapel `Open Sans Regular,Arial Unicode MS Regular`. Nach Ergänzen von `PropertyFactory.textFont(arrayOf("Noto Sans Regular"))` wurde die funktionierende Anzeige bestätigt. Ohne Clustering waren zuvor bereits Einzelpunkte sichtbar; der Datenabruf lieferte ebenfalls alle sechs Meldungen.

## Ergebnis

Die manuellen Tests zeigen, dass nahe Meldungen gebündelt und mit ihrer Anzahl dargestellt werden. Beim Zoomen wechselt die Anzeige zwischen Clustern und Einzelmeldungen. Nach zusätzlichen Meldungen und Aktualisieren wird die Clusterzahl neu berechnet. Auch die Einzelmeldung und die leere Meldungsliste wurden erfolgreich geprüft.

Damit sind die manuellen Kernprüfungen von Ticket11 abgeschlossen. Die Ergebnisse beruhen auf den Prüfungen im Emulator und dem API-Abruf. Ein separater automatisierter Build- oder Testlauf wurde dafür nicht dokumentiert.
