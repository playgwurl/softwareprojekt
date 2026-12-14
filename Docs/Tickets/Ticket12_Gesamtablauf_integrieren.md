**Reminder:** Create a separate branch for this ticket (for example, `Integration_Ticket12`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Android-App, API und SQLite zu einem durchgängigen Meldeablauf integrieren

# Produktversion

[8d13902](https://github.com/playgwurl/softwareprojekt/commit/8d13902fd147ebc4a0c9d102a0a2ffb642a7cee6)

# MPM-Netzplan-Assignment

- **I:** Komponenten integrieren und den gesamten Ablauf prüfen.

# Requirement

- **FA-02, FA-05, FA-07:** Melden, dauerhaft speichern und gemeinschaftlich anzeigen.
- **FA-08, FA-09, FA-11:** Doppelerkennung, Wiederholungsregel und Hotspots im Gesamtablauf berücksichtigen.
- **NFA-04:** Persistenz über Neustarts hinweg prüfen.

# Ausführungsumgebung

- Android-App, ASP.NET-Core-API und SQLite aus den vorangehenden Umsetzungstickets.

# Systemressourcen

- Mindestens ein Android-Emulator oder Testgerät und lokal gestartetes Backend; für den Gemeinschaftseffekt zwei getrennte App-Installationen oder gleichwertige Testläufe.

# Erwartetes Verhalten

- Eine auf Android ausgelöste Testmeldung wird über die API in SQLite gespeichert und anschließend in der Karte wieder abgerufen.
- Eine zweite App-Instanz kann die Meldung sehen, ohne selbst etwas gemeldet zu haben.
- Nach Neustart von Backend und App bleibt die gespeicherte Meldung sichtbar; doppelte Übertragung und Hotspot-Darstellung funktionieren im integrierten Ablauf.
- Integrationsschritte und Ergebnisse sind reproduzierbar dokumentiert; gefundene Fehler werden in passenden Tickets erfasst.

# Beobachtetes Verhalten

- Teststand: Branch `Integration_Ticket12`, Commit `8d13902`.
- Testumgebung: lokales ASP.NET-Core-Backend mit separater SQLite-Testdatenbank; zwei Android-Emulatoren, jeweils API 37.
- Das Backend lief auf Port 5244. Die App erreichte es über `http://10.0.2.2:5244/api/meldungen`.

## Integrationstests

| Prüfung | Durchführung | Beobachtetes Ergebnis |
|---|---|---|
| Melden, speichern und anzeigen | Auf Emulator 1 den Standort auf etwa `52.12050, 11.62760` setzen, eine Meldung senden und die Karte aktualisieren. | Erfolgsmeldung; roter Punkt auf der Karte. `GET /api/meldungen` lieferte die Meldung mit passenden Koordinaten und Zeitstempel. |
| Gemeinschaftliche Anzeige | App auf Emulator 2 öffnen, ohne eine eigene Meldung abzugeben. | Die vorhandenen Meldungen von Emulator 1 waren sichtbar. |
| Neustart | App und Backend neu starten, anschließend die App erneut öffnen und die API abrufen. | Die gespeicherte Meldung blieb auf der Karte und über die API sichtbar. |
| Wiederholte Meldung | Von Emulator 1 erneut am selben Standort melden. | HTTP 409; die API enthielt weiterhin nur die ursprüngliche Meldung. |
| Meldung außerhalb des Sperrradius | Auf Emulator 1 den Standort auf etwa `52.12086, 11.62760` setzen und erneut melden. | Erfolgsmeldung; nach Aktualisierung wurden zwei nahe Meldungen als Cluster dargestellt. |
| Hotspot | In den Cluster mit der Zahl 2 hinein- und wieder herauszoomen. | Beim Hineinzoomen erschienen zwei rote Punkte; beim Herauszoomen wieder ein Cluster mit der Zahl 2. |
| Doppelte Übertragung | Dieselbe Meldung mit unveränderter Meldungs-ID und gleichem Inhalt zweimal per API senden. | Erste Antwort: HTTP 201; zweite Antwort: HTTP 200. Die API enthielt genau einen Datensatz mit dieser Meldungs-ID. |
| Andere Installation am selben Ort | Auf Emulator 2 am ersten Standort eine Meldung senden und aktualisieren. | Erfolgsmeldung; der Cluster zeigte 3. Nach Aktualisierung zeigte auch Emulator 1 den Cluster mit 3. |

Die Prüfung der doppelten Übertragung erfolgte in diesem Test direkt über die API. Der Android-Wiederholungsversuch ist zusätzlich in Ticket09 dokumentiert.

# Zusammenfassung

Der integrierte Meldeablauf wurde auf dem angegebenen Stand erfolgreich geprüft. Meldungen wurden über Android erstellt, über die API abgerufen und nach Neustarts weiterhin angezeigt. Gemeinschaftliche Anzeige, Wiederholungsregel und Hotspot-Darstellung funktionierten in den beschriebenen Testfällen. Die API speicherte eine doppelt übertragene Meldung nur einmal.

Detaillierte Testergebnisse und Screenshots: [Ticket12 – Tests](../TicketDocumentary/Ticket12_Tests.md).

