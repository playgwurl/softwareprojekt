# Ticket04 – Tests der Android-Kartenansicht

Referenz zu [Ticket04](../Tickets/Ticket04_Android_Kartenansicht.md).

| Prüfung | Erwartetes Ergebnis | Stand |
|---|---|---|
| MapLibre-Abhängigkeit und Internetberechtigung | Bibliothek und Internetberechtigung sind eingetragen. | Im Quellcode bestätigt: MapLibre `13.7.1`, `implementation(libs.maplibre)` und `android.permission.INTERNET`. |
| Kartenkomponente statisch prüfen | Die zuvor gefundenen Syntax- und Namensfehler sind korrigiert. | Durch erneute Quellcodeprüfung bestätigt. |
| Gradle-Synchronisation und Android-Debug-Build | Die Abhängigkeiten werden aufgelöst; `:app:assembleDebug` erzeugt eine Debug-APK. | App-Lauf durch Nutzerin bestätigt; separates Sync-/Buildprotokoll mit Versionen und Ergebnis nicht vorgelegt. Der Assistent hat den aktuellen Stand nicht gebaut. |
| Hauptansicht beim App-Start | Die App startet direkt mit einer auf Magdeburg ausgerichteten Karte. | Laut Nutzerinnenrückmeldung erfolgreich. Im Code bestätigt: `MainActivity` ruft `MapScreen()` auf; Startposition `52.1205, 11.6276`, Zoom `14.0`. |
| Kartenmaterial laden | Bei Internetverbindung wird die Karte geladen. | Laut Nutzerinnenrückmeldung erfolgreich. Im Code wird der OpenFreeMap-Stil `https://tiles.openfreemap.org/styles/liberty` geladen. |
| Karte verschieben | Die Karte lässt sich verschieben. | Durch allgemeine Nutzerinnenrückmeldung zu den besprochenen Kartenprüfungen bestätigt; kein separater Testablauf dokumentiert. |
| Karte zoomen | Die Karte lässt sich vergrößern und verkleinern. | Nutzerin bestätigt Doppeltippen und simulierte Zwei-Finger-Zoom-Geste im Android-Emulator auf einem Mac; Simulation mit gedrückter Control-Taste. |
| Meldebutton erreichen | Ein sichtbarer und bedienbarer Meldebutton liegt über der Karte. | Im Code vorhanden: `kostenloser Parkplatz melden`, unten mittig mit `40.dp` Abstand. Nutzerin bestätigt die besprochenen Buttonprüfungen als erfolgreich. |
| Meldebutton antippen | Der Button gibt eine vorläufige Rückmeldung; Standortermittlung und Senden folgen in Ticket07. | Im Code: Toast `Meldefunktion folgt in Ticket07`. Durch Nutzerinnenrückmeldung zu den Buttonprüfungen bestätigt. |
| Quellenangaben erreichen | Die Kartenquellen sind über die Anzeige am Kartenrand erreichbar; der Button verdeckt sie nicht. | Nutzerin bestätigt die besprochenen Prüfungen und ausdrücklich das Informationssymbol. Keine eigene visuelle Prüfung durch den Assistenten. |
| Kartenansicht ohne Backend | Bei gestopptem Backend und bestehender Internetverbindung bleibt die Karte bedienbar. | Allgemeine positive Rückmeldung zu den Kartenprüfungen liegt vor; Backend-Stopp nicht separat beschrieben. Im Kartenquellcode ist kein Backendzugriff vorhanden. |
| Trennung der Oberflächenlogik | Die Kartenansicht setzt keinen Meldungszugriff voraus. | Durch Quellcodeprüfung bestätigt: separate Kartenkomponente, kein Backend- oder Meldungszugriff; Einbindung über `MainActivity`. |
| Vereinbarte Android-Testumgebungen (NFA-08) | Die Ansicht läuft auf den vereinbarten Testumgebungen. | Android-Emulator auf einem Mac bestätigt. Emulatormodell, Android-/API-Version und Abdeckung aller vereinbarten Umgebungen noch offen. |
| Ergänzende Prüfung: Lebenszyklus und Wiederherstellung | Hintergrundwechsel und Activity-Neuerstellung werden geprüft; das Verhalten der Kartenposition wird erfasst. | Noch nicht gesondert getestet. Lifecycle-Weiterleitung vorhanden; `onCreate(null)` stellt keinen gespeicherten Kartenzustand wieder her. |

Die Laufzeitergebnisse beruhen auf Rückmeldungen der Nutzerin. Der Assistent hat den Quellcode gelesen und ausschließlich die Dokumentation aktualisiert; eigene Build- oder Emulatorprüfungen wurden für diesen Stand nicht ausgeführt.

## Früherer Fehlerfall

Beim lokalen OSM-Rasterstil meldete die Nutzerin HTTP 403. Nach Wechsel auf OpenFreeMap wurde das Problem als erledigt bestätigt. Die genaue Ursache der früheren Ablehnung ist ohne Logcat-Auszug und betroffene Anfrage nicht nachgewiesen.
