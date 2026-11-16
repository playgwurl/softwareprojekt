**Reminder:** Create a separate branch for this ticket (for example, `Karte_Ticket04`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Android-Hauptansicht mit Karte von Magdeburg erstellen

# Produktversion
Android-App `1.0` (`versionName = "1.0"`, `versionCode = 1`). Umsetzungsstand im Git-Commit `9c0a581` auf dem Branch `ticket04-MdMap`.

# MPM-Netzplan-Assignment
- **C:** Android-App und Kartenansicht aufbauen.

# Requirement
- **FA-01:** Karte von Magdeburg anzeigen, verschieben und zoomen.
- **NFA-01, NFA-08:** Hauptansicht einfach bedienen und auf vereinbarten Android-Testumgebungen ausführen.
- **NFA-09:** Oberflächenlogik von späterem Netzwerk- und Datenzugriff trennen.

# Ausführungsumgebung
- Kotlin/Android Studio mit Emulator; Kartenanbieter und getestete Versionen bei Bearbeitung dokumentieren.

# Systemressourcen
- Android-Emulator oder Testgerät; Internetzugang für Kartenmaterial, falls der gewählte Anbieter ihn benötigt.

# Erwartetes Verhalten
- Die App startet direkt mit einer auf Magdeburg ausgerichteten Karte, die sich verschieben und zoomen lässt.
- Ein Meldebutton ist in der Hauptansicht erreichbar; seine Standort- und Sendefunktion folgt in Ticket07.
- Die Ansicht läuft auf den für NFA-08 festgelegten Testumgebungen, ohne bereits Meldungen aus dem Backend vorauszusetzen.

# Beobachtetes Verhalten
- Vor Umsetzung: Die Hauptansicht enthielt die Compose-Begrüßung `Hello Android!`; Karte und Meldebutton fehlten.
- Nach Umsetzung: Die App zeigt eine auf Magdeburg ausgerichtete Karte mit Startzoom `14.0`. Verschieben, Doppeltippen und die simulierte Zwei-Finger-Zoom-Geste wurden durch die Nutzerin im Android-Emulator auf einem Mac bestätigt; die Gestensimulation funktionierte dort mit gedrückter Control-Taste.
- Der sichtbare Meldebutton zeigt beim Antippen den Hinweis `Meldefunktion folgt in Ticket07`. Das Informationssymbol der Kartenquellen wurde ebenfalls bestätigt.
- Emulatormodell und Android-/API-Version wurden nicht festgehalten. Die vollständige Abdeckung der vereinbarten NFA-08-Testumgebungen und ein gesonderter Test mit gestopptem Backend sind damit noch nicht nachgewiesen.

# Zusammenfassung
MapLibre Native `13.7.1` wurde eingebunden und der Internetzugriff im Android-Manifest ergänzt. Die Hauptansicht verwendet eine eigene Compose-Kartenkomponente mit nativer `MapView` und Lebenszyklusweiterleitung. Der OpenFreeMap-Stil `https://tiles.openfreemap.org/styles/liberty` wird direkt geladen; die Startkamera zeigt Magdeburg bei `52.1205, 11.6276` mit Zoom `14.0`.

Ein zunächst verwendeter lokaler OSM-Rasterstil führte laut Nutzerinnenrückmeldung zu HTTP 403. Nach Wechsel auf OpenFreeMap war das Problem erledigt; die genaue frühere Ursache wurde nicht abschließend nachgewiesen. Der Meldebutton liegt über der Karte und gibt vorerst nur einen Hinweis aus. Standortermittlung und Senden folgen in Ticket07; die Kartenkomponente benötigt keinen Backend- oder Meldungszugriff.

Kartenanzeige, Bedienung und Buttonreaktion wurden durch die Nutzerin im verwendeten Emulator erfolgreich erprobt. Ein eigenes Buildprotokoll des Assistenten liegt nicht vor. Die Änderungen wurden mit Commit `9c0a581` gespeichert und auf `ticket04-MdMap` gepusht; Ticket04 wurde anschließend über Pull Request #22 in `main` gemergt.

