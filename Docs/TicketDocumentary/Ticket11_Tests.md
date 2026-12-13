# Ticket11 – Tests der Hotspot-Darstellung

Referenz: [Ticket11](../Tickets/Ticket11_Hotspots.md), [Aufbauprotokoll](Ticket11_Protokoll.md). Stand: 13.12.2026.

## Testumgebung und Nachweise

Gerät/Emulator, Android-Version, Backend-Adresse und getesteter Commit sind beim Test zu ergänzen. Bisher wurden für die neue Umsetzung keine Build- oder Laufzeitprüfungen ausgeführt.

## Quelltextprüfung

Clusteroptionen, Einzelpunktfilter, Clusterkreis und Anzahl-Layer sind vorhanden. Bei der Durchsicht wurde `count.setProperties` statt `counts.setProperties` gefunden. Korrektur angeleitet; noch kein Buildnachweis.

## Geplante Prüfungen

Isolierte Testdaten verwenden. A: 52.12050, 11.62760; B: 52.12055, 11.62765; C: 52.12060, 11.62770. Jede Meldung erhält eine eigene Meldungs-ID.

| Fall | Nutzeraktion / Vorbereitung | Erwartetes Ergebnis | Status |
|---|---|---|---|
| T11-01 Einzelmeldung | Nur A laden. | Einzelner roter Punkt. | Offen |
| T11-02 Gruppe | A und B laden, Zoom 14. | Ein Cluster mit Anzahl 2. | Offen |
| T11-03 Zusätzliche Meldung | C ergänzen und aktualisieren. | Clusteranzahl steigt auf 3. | Offen |
| T11-04 Hineinzoomen | Auf Zoom 16 oder näher zoomen. | Einzelmeldungen statt Cluster; bei Bedarf weiter zoomen, um nahe Punkte zu unterscheiden. | Offen |
| T11-05 Herauszoomen | Wieder Zoom 14 einstellen. | Cluster mit Anzahl 3 erscheint erneut. | Offen |
| T11-06 Leere Liste | Leere Meldungsliste laden. | Meldungspunkte und Cluster verschwinden. | Offen |
| T11-07 Bedeutung | Beschriftung und Legende prüfen. | Anzahl bezeichnet Meldungen; keine Zusage freier Plätze oder Parkberechtigung. | Offen |

## Ergebnis

Noch keine Testabnahme. Erwartete Ergebnisse sind keine beobachteten Ergebnisse.

## Sichtprüfung anhand Screenshot vom 13.12.2026

Die App zeigt die Basiskarte im Pixel-10a-Emulator (API 37.0 laut Screenshot). Die Infobox überschneidet sich oben mit Statusleiste/Kameraausschnitt. Außerdem erscheint „Meldungen konnten nicht geladen werden. Bitte erneut versuchen.“ Die Clusterfunktion ist damit noch nicht nachgewiesen. Kürzung der Legende und Abstand zur Statusleiste sind angeleitet, aber noch nicht bestätigt.

## Vorbereitung der Testmeldungen

Anleitung zum Einfügen von drei nahen Meldungen und einer entfernten Einzelmeldung über `POST http://localhost:5244/api/meldungen` bereitgestellt. Ausführung noch offen. Für den gezielten Test 2 → 3 zunächst nur A und B anlegen und C erst anschließend ergänzen. Ein gemeinsames Einfügen aller drei nahen Punkte prüft nur den Cluster mit 3; vorhandene weitere Meldungen können die Anzahl erhöhen.

## Zwischenstand – Screenshot 16:56

Nutzerin berichtet nur eine sichtbare Meldung. Screenshot zeigt eine weit herausgezoomte Karte und den dauerhaft vorgesehenen Aktualisieren-Button, ohne Lade- oder Fehlertext. Die Infobox überschneidet sich nicht mehr mit der Statusleiste. Anzahl gespeicherter Testmeldungen und Clusteranzeige sind noch ungeklärt; als nächster Diagnoseschritt ist ein GET-Abruf der API angeleitet. Keine erfolgreiche Clusterabnahme.

## API-Nachweis – 13.12.2026

Die von der Nutzerin geteilte Ausgabe von `GET http://localhost:5244/api/meldungen` enthält sechs Meldungen: zwei ältere nahe (52.1205, 11.6276) sowie alle vier neu angelegten Testmeldungen. Das Einfügen der Testdaten und der Abruf am Rechner sind damit bestätigt. Fünf Meldungen liegen eng beieinander; die sechste liegt bei (52.1305, 11.6476). Bei Zoom 14 ist daher ein Cluster mit 5 und ein separater Punkt zu erwarten. Bei weiterem Herauszoomen können alle sechs zusammengefasst werden. Die Darstellung in der App bleibt zu prüfen.

## Diagnose – Daten in der App

Die Nutzerin bestätigt die temporäre Anzeige „Geladene Meldungen: 6“, sieht jedoch keine Meldungspunkte. Damit ist der Empfang der sechs Meldungen im Controller bestätigt; die Kartendarstellung ist weiterhin fehlerhaft. Nächster angeleiteter Diagnoseschritt: Clustering vorübergehend deaktivieren und App neu starten. Erwartung: rote Einzelpunkte (nahe/identische Punkte können sich überdecken). Ergebnis noch offen.

## Diagnose – Clustering und Schrift

Ohne Clustering sieht die Nutzerin drei unterscheidbare Punkte am Hassel; überlagerte Punkte sind möglich. Mit Clustering weiterhin keine bestätigte Anzeige. Emulator-Log zeigt wiederholt HTTP 404 für den Standardschriftstapel `Open Sans Regular,Arial Unicode MS Regular`; dadurch kann die Clusterzahl nicht dargestellt werden. Explizite Wahl einer vom Basisstil verwendeten Schrift ist als Korrektur angeleitet. Dies erklärt fehlende Zahlen, beweist aber noch nicht die Ursache fehlender Kreise.

## Erfolgreiche Anzeige nach Schriftkorrektur – 13.12.2026

Nach expliziter Wahl von `Noto Sans Regular` im Anzahl-SymbolLayer bestätigt die Nutzerin: „jz geht es“. Damit ist die sichtbare Anzeige nach der Korrektur durch Nutzerrückmeldung bestätigt. Ein Screenshot mit genauer Clusterzahl, die Prüfung des Auflösens beim Zoomen und der Änderung nach einer zusätzlichen Meldung stehen noch aus; die vollständige Testabnahme ist weiterhin offen.

## Bestätigter Zoomtest – 13.12.2026

Die Nutzerin bestätigt die unmittelbar zuvor angeleiteten Prüfungen mit „jap, alles passt“: Cluster mit Anzahl 5 am Hassel, Auflösen in rote Einzelpunkte beim Hineinzoomen sowie erneutes Bündeln beim Herauszoomen. Identische Positionen können sich weiterhin überdecken. Nachweis: Nutzerrückmeldung; kein neuer Screenshot oder automatisierter Testlauf. Damit sind T11-04 und T11-05 für den vorhandenen Datenbestand bestätigt. Die Gruppendarstellung ist mit 5 statt dem isolierten Testbestand von 2 bestätigt.

Noch offen sind insbesondere die Änderung der Clusterzahl nach einer zusätzlichen Meldung (T11-03), der isolierte Einzelmeldungsfall und die leere Liste.

## Aktualisierung nach zusätzlicher Meldung – noch ungeklärt

Nach Anleitung zum Melden am Hassel und anschließendem Aktualisieren berichtet die Nutzerin, dass sich die Clusterzahl nicht ändert. T11-03 ist damit nicht bestanden/weiter offen. Erfolgsbestätigung des Sendens, neue Gesamtzahl im Controller und tatsächlich gespeicherte Koordinaten sind noch zu prüfen. Aus dem unveränderten Cluster allein folgt noch kein Fehler der Clusterneuberechnung.

## Präzisierung der Aktualisierungsprüfung

Die Nutzerin bestätigt nun 9 bei „Geladene Meldungen“, die Clusterzahl bleibt unverändert. Damit lädt der Controller zusätzliche Meldungen; eine erfolgreiche Änderung der Clusterzahl ist weiterhin nicht bestätigt. Die Koordinaten der neuen Meldungen werden als nächster Diagnoseschritt geprüft. Neue Positionen außerhalb des Clusters könnten die unveränderte Anzahl erklären; dies ist bislang nur eine Hypothese.

## Korrektur und Ergebnis der Aktualisierungsprüfung

Die Nutzerin korrigiert ihre vorherige Aussage: Auch die Zahl im Clusterkreis hat sich geändert. Damit ist T11-03 für den vorhandenen Datenbestand durch Nutzerrückmeldung bestätigt: Nach zusätzlichen Meldungen und Aktualisieren steigt die geladene Gesamtzahl auf 9 und die Clusterzahl ändert sich ebenfalls. Der genaue neue Zahlenwert im Kreis wurde nicht genannt. Die vorherige Annahme eines unveränderten Clusters ist damit überholt; eine weitere Positionsdiagnose ist hierfür nicht erforderlich.

## Isolierte Restprüfungen – Anleitung

Der Quelltext liest `Database:Path` aus der Konfiguration und legt eine fehlende SQLite-Datenbank automatisch an. Für den Leerdatentest ist ein Neustart mit `Database__Path` auf eine neue Datei in einem mittels `mktemp -d` erzeugten Verzeichnis angeleitet. Die normale Datenbank `Backend/data/freepark.db` wird dabei nicht verändert. Nach Aktualisieren müssen bisherige Punkte verschwinden. Danach genau eine Meldung anlegen und erneut aktualisieren: einzelner roter Punkt ohne Clusterzahl. Beide Ergebnisse sind noch offen. Nach dem Test Backend ohne die temporäre Umgebungsvariable normal starten.

## Bestätigte Restprüfungen – 13.12.2026

Die Nutzerin bestätigt beide zuletzt angeleiteten Fälle mit „jap, passt“: Nach Wechsel auf die separate leere Datenbank und Aktualisieren verschwinden die Meldungspunkte und Cluster; nach genau einer erfolgreichen Meldung und erneutem Aktualisieren erscheint ein roter Einzelpunkt ohne Clusterzahl. T11-01 und T11-06 sind damit durch Nutzerrückmeldung bestanden.

## Aktueller Abnahmestand

| Prüfung | Ergebnis | Nachweis |
|---|---|---|
| Einzelmeldung | Bestanden | Nutzerrückmeldung zum isolierten Test |
| Nahe Meldungen mit Anzahl | Bestanden mit vorhandenem Cluster von 5; isolierter Zweierfall nicht separat ausgeführt | Nutzerrückmeldung |
| Zusätzliche Meldungen / Aktualisieren | Bestanden; Gesamtzahl 9, Clusterzahl ebenfalls geändert | Nutzerrückmeldung |
| Hinein- und Herauszoomen | Bestanden | Nutzerrückmeldung |
| Leere Liste | Bestanden | Nutzerrückmeldung zum isolierten Test |
| Bedeutung der Anzeige | Hinweis zu fehlender Aussage über freie Plätze/Parkberechtigung sichtbar | Screenshot 16:56 |

Die zentralen manuellen Funktionsfälle von Ticket11 sind bestätigt. Frühere Offen-Vermerke beschreiben die damaligen Zwischenstände. Ein separater automatisierter Build-/Testlauf wurde in dieser Umsetzung nicht durchgeführt; die App wurde von der Nutzerin im Emulator ausgeführt.
