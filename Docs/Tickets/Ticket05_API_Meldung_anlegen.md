**Reminder:** Create a separate branch for this ticket (for example, `MeldeAPI_Ticket05`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

API zum Prüfen und Speichern einer Parkplatzmeldung umsetzen

# Produktversion

**4793682**

# MPM-Netzplan-Assignment

- **D:** API für Prüfung, Speicherung und Abruf umsetzen.

# Requirement

- **FA-05 bis FA-07:** Meldung entgegennehmen, Eingaben einschließlich der Lage innerhalb der offiziellen Stadtgrenze Magdeburgs prüfen und gültige Daten speichern.
- **FA-11:** Installations-ID als Teil der Meldung entgegennehmen und eine spätere Ablehnung durch die Radiusprüfung als eigenes Ergebnis zurückgeben können.
- **NFA-04, NFA-06, NFA-09:** Erfolg erst nach Speicherung melden, verschlüsselte Kommunikation vorsehen und Datenzugriff kapseln.

# Ausführungsumgebung

- C#/ASP.NET Core
- SQLite
- API-Vertrag

# Systemressourcen

- Lokal gestartetes Backend mit beschreibbarer SQLite-Datei; API-Testwerkzeug oder automatisierter Test.

# Erwartetes Verhalten

- Ein API-Endpunkt nimmt Installations-ID, technische Meldungs-ID und Koordinaten an. Er prüft Pflichtfelder, gültige Koordinaten und die Lage innerhalb der offiziellen Stadtgrenze Magdeburgs mit allen Stadtteilen. Ungültige Eingaben und Standorte außerhalb werden ohne Datenbankeintrag abgelehnt; außerhalb des Stadtgebiets gilt die vereinbarte `422`-Antwort.
- Vor der Umsetzung der Stadtgrenzenprüfung werden die offizielle Grenzdatenquelle, ihr Datenstand und die Behandlung von Punkten exakt auf der Grenze dokumentiert.
- Eine zulässige Meldung wird zusammen mit der Installations-ID und einem serverseitigen Zeitstempel gespeichert; erst danach erhält der Client eine erfolgreiche Antwort.
- Der API-Vertrag sieht ein unterscheidbares Ergebnis für eine nach FA-11 abgelehnte neue Meldung vor. Die Radiusprüfung selbst wird in Ticket10 umgesetzt.
- Die in diesem Ticket umgesetzten Antwortformate und Fehlerfälle entsprechen dem dokumentierten API-Vertrag. Die Konfiguration für verschlüsselte Kommunikation enthält keine Geheimnisse im Repository.
- Ticket05 liefert zunächst den gültigen Neuanlagepfad und die Eingabe-/Stadtgebietsprüfung. Die vertragsgemäße Behandlung wiederholter Übertragungen derselben ID (`200 bereits_gespeichert` beziehungsweise `409` bei verändertem Inhalt) folgt in Ticket09; die Radiusprüfung folgt in Ticket10. Der vollständige Melde-Endpunkt wird erst nach diesen Tickets gegen den gesamten Vertrag geprüft.

# Beobachtetes Verhalten

- `POST /api/meldungen` implementiert: JSON einlesen, Pflichtfelder/UUIDs/Koordinaten prüfen, Polygonprüfung ausführen und über `MeldungRepository` speichern.
- Stadtgrenzenprüfung lädt `data/magdeburg_simplify0.geojson` beim Start. Datei wird in Build-/Publish-Ausgabe kopiert.
- Grenzpunkte werden mit numerischer Toleranz `1e-10` Grad akzeptiert. Implementierung unterstützt ein Polygon mit genau einem Außenring, keine Löcher oder MultiPolygone.
- Erfolg erst nach Speicherung: `201` mit `meldungId`, `status: gespeichert` und serverseitigem UTC-`zeitstempel`.
- Fehlerstruktur mit `fehlercode` und `nachricht`: `400 UNGUELTIGE_DATEN`, `422 AUSSERHALB_STADTGEBIET`, `500 INTERNER_FEHLER` bei SQLite-Fehlern.
- **40 automatisierte Tests erfolgreich**, keine fehlgeschlagen oder übersprungen: 25 Eingabe-/JSON-, 9 Stadtgrenzen- und 6 Repository-Testfälle.
- Manuell bestätigt: gültige Speicherung, Ablehnung außerhalb des Polygons, fehlende Installations-ID, fehlerhaftes JSON und Koordinaten als Zeichenkette. Für die geprüften identifizierbaren Ablehnungen kein Datenbankeintrag.
- Per API gespeicherte Meldung bleibt nach Backend-Neustart mit ursprünglichem Zeitstempel erhalten.
- Wiederholte Meldungs-ID liefert momentan `500`; vertragsgemäße Duplikatbehandlung folgt in Ticket09.
- Lokales HTTPS mit Entwicklungszertifikat eingerichtet;,nach anfänglichem Vertrauensfehler wurde der HTTPS-Prüfschritt als erfolgreich bestätigt. Die manuellen POST-Nachweise liefen über HTTP.

# Zusammenfassung

Die API zum Anlegen einer Parkplatzmeldung ist umgesetzt und im beschriebenen Umfang geprüft. Damit ist der Ablauf von der Meldungsannahme bis zur dauerhaften Speicherung nutzbar. Umsetzung und Grenzdaten sind im [Aufbauprotokoll](../TicketDocumentary/Ticket05_Protokoll.md), Prüfergebnisse und bekannte Einschränkungen in [Ticket05 – Tests](../TicketDocumentary/Ticket05_Tests.md) dokumentiert.
