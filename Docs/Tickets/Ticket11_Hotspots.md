**Reminder:** Create a separate branch for this ticket (for example, `Hotspots_Ticket11`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Nahe Meldungen zu erkennbaren Hotspots zusammenfassen

# Produktversion

1a75367

# MPM-Netzplan-Assignment

- **H:** Nahe Meldungen als Hotspots darstellen.

# Requirement

- **FA-09:** Räumlich nahe Meldungen bündeln und ihre Anzahl sichtbar machen.
- **NFA-07:** Hotspots als Häufung von Meldungen darstellen, ohne freie Stellplätze oder Parkberechtigung zu behaupten.

# Ausführungsumgebung

- Android-Kartenansicht und Meldungsabruf aus Tickets04 und 08; gegebenenfalls Backend-Anpassung nach dokumentierter Entscheidung.

# Systemressourcen

- Emulator oder Testgerät; Testdaten mit einzelnen und räumlich nahen Meldungen.

# Erwartetes Verhalten

- Die Gruppierungsregel und der Ort ihrer Umsetzung (App oder Backend) sind dokumentiert.
- Nahe Testmeldungen erscheinen als ein Hotspot; die Anzahl der enthaltenen Meldungen ist erkennbar. Einzelne Meldungen bleiben auffindbar.
- Die Beschriftung und Darstellung beziehen sich auf Nutzermeldungen, nicht auf aktuell freie Plätze oder rechtlich geprüftes Parken.
- Reproduzierbare Tests prüfen Einzelmeldung, Gruppe und Änderung nach zusätzlicher Meldung.

# Beobachtetes Verhalten

- Die Clusterzahl war zunächst wegen einer nicht ladbaren Standardschrift unsichtbar. Nach Umstellung auf „Noto Sans Regular“ wurde sie korrekt angezeigt.
- Bei Zoomstufe 14 wurden fünf nahe Meldungen am Hassel als türkiser Cluster mit der Zahl 5 dargestellt. Eine einzelne Meldung erschien als roter Punkt ohne Clusterzahl.
- Beim Hineinzoomen löste sich der Cluster in rote Einzelpunkte auf, beim Herauszoomen wurden die Meldungen erneut zusammengefasst. Meldungen mit identischen Koordinaten können sich in der Einzelansicht überdecken.
- Nach zusätzlichen Meldungen und erneutem Aktualisieren stieg die geladene Gesamtzahl auf neun Meldungen, auch die Clusterzahl änderte sich.
- Bei einer leeren Testdatenbank verschwanden nach dem Aktualisieren alle Meldungspunkte und Cluster. Die Basiskarte blieb sichtbar.
- Der Hinweistext war unterhalb der Statusleiste sichtbar und enthielt keine Zusage freier Stellplätze oder einer Parkberechtigung.

# Zusammenfassung

- Nahe Meldungen werden direkt in der App durch MapLibre zu türkisen Hotspots mit Meldungsanzahl zusammengefasst. Der Clusterradius beträgt 50 Bildschirmpixel (ab Zoomstufe 15 erscheinen die Meldungen als rote Einzelpunkte)
- Nach zusätzlichen Meldungen und erneutem Aktualisieren werden die Cluster und ihre Anzahl angepasst.
- Die manuellen Kernprüfungen zu Einzelmeldungen, Gruppen, Zoomverhalten, Aktualisierung und leerer Liste sind abgeschlossen. Meldungen mit identischen Koordinaten können sich in der Einzelansicht weiterhin überdecken.
