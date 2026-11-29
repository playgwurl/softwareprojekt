# Ticket07 – Tests der Standorterfassung und des Meldebuttons

Referenz: [Ticket07](../Tickets/Ticket07_Standort_und_Meldebutton.md), [Aufbauprotokoll](Ticket07_Protokoll.md). Stand: 28.11.2026.

## Testumgebung und Nachweise

Android Studio auf macOS, Emulator Pixel 10a mit Android 17 / API 37.0 (arm64 laut Device Manager). Arbeitsbranch `Ticket07_Meldungen`; genaue Commit-ID und separates Buildprotokoll nicht erfasst. Die App verwendet für den lokalen Debug-Test `http://10.0.2.2:5244/api/meldungen`. HTTP ist im Debug-Manifest erlaubt.

Nachweis der erfolgreichen Ausführung: von der Nutzerin bereitgestellter Screenshot „Screenshot 2026-11-28 at 8.08.58 PM.png“, Aufnahme am 28.11.2026 um 20:08:58 Uhr. Er zeigt die Karte und den Toast „Parkmöglichkeit erfolgreich gemeldet“. Der Screenshot wurde in der Unterhaltung geprüft; er ist nicht als Datei im Repository abgelegt.

Es wurde zum Testpunkt `52.1205, 11.6276` und zum Aktivieren des GPS-Signals unter „Extended Controls → Location“ angeleitet. Die tatsächlich gesendeten Koordinaten, IDs und der Datenbankeintrag wurden nicht separat ausgelesen.

## Durchgeführte Prüfung

| Prüfung | Beobachtung | Status / Grenze des Nachweises |
| --- | --- | --- |
| App im Emulator ausführen | Karte ist im Screenshot sichtbar; App verarbeitet den Meldevorgang. | Laufende App bestätigt. Kein separates Build-/Syncprotokoll vorhanden. |
| Meldung senden und Erfolgsanzeige prüfen (T07-12, Teilprüfung) | „Parkmöglichkeit erfolgreich gemeldet“ sichtbar. Der Code zeigt dies bei HTTP `200` oder `201`. | Erfolgsanzeige nach Backendantwort bestätigt. Konkreter HTTP-Status, Antwortinhalt und SQLite-Datensatz nicht separat geprüft. |
| Frühere Ablehnung einordnen | Nutzerin nannte „HTTP status 222“. Der Code meldet eine ausdrückliche Ablehnung nur bei `400`, `409` oder `422`. | Exakter Status und Ursache unbestätigt; kein bestandener Test der Stadtgebietsablehnung. |

## Quelltextprüfung des aktuellen Stands

Diese Feststellungen ersetzen keine Laufzeittests:

| Bestandteil | Im Code vorhanden |
| --- | --- |
| Berechtigungen | Internet sowie genaue/ungefähre Standortberechtigung; Anfrage erst über den Button, genaue Freigabe erforderlich. |
| Standortanforderung | Einmalige Abfrage, GPS bevorzugt, sonst Netzwerk; Abbruchsignal und 15 Sekunden Timeout. |
| Messwertprüfung | Endliche geografisch gültige Koordinaten, vorhandene Genauigkeit, maximal 50 Meter Ungenauigkeit und maximal 30 Sekunden Alter; negative Genauigkeit/Alter abgelehnt. Grenzen vorläufig. |
| Abbruch | Nur aktive Abfrage verarbeitet Antworten; `ON_PAUSE` und `onDispose` brechen die Standortabfrage ab. Kartenbereinigung bleibt erhalten. |
| Installations-ID | UUID in SharedPreferences; gleicher Schlüssel `installation_id` beim Lesen und Schreiben. |
| Meldungsdaten | Neue UUID je neuem Vorgang; unveränderliche IDs und Koordinaten in `ParkingReport`. |
| Offene Meldung | Vor Übertragung lokal als JSON abgelegt, beim Aufbau wieder geladen; bei Wiederholung keine neue Standortabfrage oder ID-Erzeugung. `apply()` schreibt asynchron. |
| API-Anbindung | JSON-POST mit vier vereinbarten Feldern, eigener Thread, Antwort auf Hauptthread, jeweils 10 Sekunden Verbindungs-/Lesezeitlimit. |
| Ergebnisbehandlung | `200`/`201`: Erfolg und offene Meldung löschen. `400`/`409`/`422`: Ablehnung und löschen. Verbindungsfehler/sonstige Status: offene Meldung behalten. |
| Mehrfachklick | `isLocating` und `isSending` verhindern innerhalb der bestehenden Ansicht parallele Vorgänge. |
| Frühere Schreibfehler | Namen des Ergebnisempfängers und `elapsedRealtimeNanos` sind im zuletzt gelesenen Code korrigiert. |

## Noch offene Laufzeit- und Abnahmetests

Die folgenden Fälle wurden **nicht als ausgeführt bestätigt**. Für jede Durchführung Datum, App-Commit, Ausgangszustand und Ergebnis ergänzen. Für HTTP-/Speicherprüfungen eine isolierte Testdatenbank verwenden.

| ID | Schritte / Testdaten | Erwartetes Ergebnis |
| --- | --- | --- |
| T07-01 | App ohne Standortberechtigung öffnen; Karte bedienen. | Kein Berechtigungsdialog beim Start, Karte bedienbar. |
| T07-02 | Ohne Freigabe erstmals Meldebutton tippen. | Gemeinsame Anfrage beider Berechtigungen. Android-Dialog hängt vom bisherigen Berechtigungszustand ab. |
| T07-03 | Berechtigung ablehnen. | Hinweis, keine Meldung, Karte bleibt nutzbar. |
| T07-04 | Nur ungefähren Standort erlauben. | Hinweis auf genaue Freigabe; keine neue Standortabfrage/Meldung. |
| T07-05 | Standortdienste ausschalten und genaue Freigabe neu erteilen. | Einschalthinweis, keine Meldung. |
| T07-06 | Genaue Freigabe vorab erteilen, Standortdienste ausschalten und melden. | Kein neuer Dialog; Einschalthinweis. |
| T07-07 | Bereits genaue Freigabe, geeigneter Standort, Backend erreichbar, keine offene Meldung. | Ohne erneuten Berechtigungsdialog einmal erfassen und senden. |
| T07-08 | Genaue Freigabe bei erreichbarem Backend erstmals erteilen. | Nach Freigabe einmal erfassen und senden; Dialogpfad gesondert prüfen. |
| T07-09 | Nach Ablehnung erneut tippen, auch ohne erneute Dialoganzeige prüfen. | Ohne genaue Freigabe keine neue Meldung; verständlicher Hinweis. |
| T07-10 | Berechtigung in Systemeinstellungen entziehen, zurückkehren und melden. | Erneute Berechtigungsprüfung; ohne Freigabe kein Fortsetzen. |
| T07-11 | App in Hintergrund und Vordergrund wechseln. | Keine selbstständig gestartete Standortabfrage; Karte weiter nutzbar. |
| T07-12 | Erfolgsmeldung mit HTTP-Antwort und Testdatenbank vergleichen. | Ein Datensatz mit gesendeten IDs/Koordinaten und serverseitigem Zeitstempel. Erfolgsanzeige bereits belegt, Datenvergleich noch offen. |
| T07-13 | Standort ohne Ergebnis beziehungsweise Timeout auslösen. | Kontrollierter Abbruch nach spätestens geplantem Timeout von 15 Sekunden; keine Übertragung. |
| T07-14 | Genauigkeit/Alter unter, auf und über 50 Metern / 30 Sekunden prüfen; fehlende Genauigkeit, ungültige Koordinaten, NaN/Unendlich und negative Werte testen. | Nur geeignete Werte passieren die Prüfung. Koordinatengrenzen: ±90 und ±180 Grad. |
| T07-15 | Mehrere neue Meldungen, danach App-Neustart und weitere Meldung; IDs vergleichen. | Gleiche Installations-ID, unterschiedliche Meldungs-IDs für neue Vorgänge. |
| T07-16 | Backend stoppen, melden, Fehler abwarten, App schließen/öffnen, Backend starten, erneut tippen; IDs/Inhalt und Datenbank vergleichen. | Offene Meldung wird unverändert erneut gesendet und nach Bestätigung gelöscht. Ein zusätzlich simulierter Antwortverlust nach Speicherung prüft mit Ticket09 die serverseitige Duplikatbehandlung. |
| T07-17 | Während Standortsuche App verlassen/Ansicht entfernen. | Abfrage und Timeout beendet; keine verspätete Ergebnisverarbeitung oder Hintergrundortung. |
| T07-18 | Standort außerhalb Magdeburgs setzen und neue Meldung senden. | Backend lehnt mit `422` ab; App zeigt Ablehnung, keine neue Speicherung. |
| T07-19 | Während Suche/Übertragung mehrfach tippen. | Innerhalb der bestehenden Ansicht kein paralleler neuer Vorgang. |
| T07-20 | Activity während Übertragung neu erstellen und anschließend erneut tippen. | Offenen Inhalt und mögliche parallele Übertragungen/verspätete Antworten gesondert prüfen; bisher nicht bestätigt. |

## Automatisierte Tests und Ergebnis

Der Assistent hat keinen Android-Build und keine automatisierten Android-Tests ausgeführt. Die vorhandenen Beispieltests prüfen Addition beziehungsweise Paketnamen und decken Ticket07 nicht ab. Neue ausführbare Tests wurden in diesem Anleitungsablauf nicht ergänzt.

Der normale Meldevorgang ist durch die Erfolgsanzeige auf dem Emulator belegt. Die übrigen Prüfungen bleiben offen; vollständige Testabnahme und unveränderte Wiederholung nach Neustart werden nicht als bestanden ausgewiesen. Die lokale HTTP-Konfiguration ersetzt keine Prüfung der späteren HTTPS-Verbindung. Vollständige Fehlerdarstellung folgt in Ticket13, serverseitige Duplikatbehandlung in Ticket09.
