# Ticket04 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte beim Aufbau der Android-Kartenansicht tatsächlich durchgeführt und geprüft wurden. Gelöst wird [Ticket04](../Tickets/Ticket04_Android_Kartenansicht.md).

Die einzelnen Prüffälle stehen in [Ticket04 – Tests](Ticket04_Tests.md).

## Ausgangslage

- Die Implementierung findet auf dem Branch `ticket04-MdMap` statt.
- Die Android-Hauptansicht zeigte zunächst die Compose-Begrüßung `Hello Android!`. Kartenbibliothek, Internetberechtigung und Meldebutton fehlten.
- Ziel ist eine direkt beim App-Start sichtbare Karte von Magdeburg, die sich verschieben und zoomen lässt, sowie ein erreichbarer Meldebutton.
- Standortermittlung und Senden folgen in Ticket07. Die Kartenansicht soll ohne Meldungen aus dem Backend funktionieren.
- Eingetragene App-Version: `1.0` (`versionCode = 1`); `minSdk = 24`, `targetSdk = 36`, `compileSdk = 36.1`.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Ticket und Dokumentationsvorlage gelesen | Anforderungen aus Ticket04 sowie Aufbau von `Ticket01_Protokoll.md` und `Ticket01_Tests.md` geprüft. |
| Kartenlösung gewählt und eingebunden | MapLibre Native `13.7.1` im Versionskatalog definiert und mit `implementation(libs.maplibre)` eingebunden. Als Kartenquelle wird inzwischen OpenFreeMap verwendet. |
| Geänderte Buildversionen erfasst | Android Gradle Plugin `9.4.1` und Gradle Wrapper `9.6.0` sind eingetragen, zuvor `9.1.1` bzw. `9.3.1`. Ein separates Buildprotokoll liegt nicht vor. |
| Internetzugriff erlaubt | `AndroidManifest.xml` enthält `android.permission.INTERNET`. Für die feste Startposition ist keine Standortberechtigung erforderlich. |
| Kartenkomponente erstellt | `Android-App/app/src/main/java/com/example/freeparkmd/ui/theme/MapScreen.kt` enthält `MapScreen`. MapLibre wird initialisiert und die native `MapView` mit `remember` gehalten. `AndroidView` bindet sie in Compose ein; MapLibre verarbeitet die Kartengesten. |
| Entwurfsfehler korrigiert | Die Schreibfehler bei `lifecycle`, `LifecycleEventObserver` und `isAtLeast` sowie der zunächst als String geschriebene Erklärungstext wurden korrigiert. Die Funktion heißt jetzt `MapScreen`; ihr Package ist `com.example.freeparkmd.app.ui.theme`. |
| Lebenszyklus angebunden | Ein `LifecycleEventObserver` leitet Start, Fortsetzen, Pause und Stopp an die Karte weiter. `onDispose` entfernt den Beobachter und zerstört die Kartenansicht. Ein Test von Hintergrundwechsel und Activity-Neuerstellung ist noch nicht gesondert dokumentiert. |
| HTTP-403-Problem bearbeitet | Zwischenzeitlich lud eine lokale Datei `osm_raster_style.json` Rasterkacheln von `tile.openstreetmap.org`. Die Nutzerin meldete HTTP 403. Nach Wechsel auf OpenFreeMap war das Problem laut Rückmeldung erledigt. Eine fehlende App-Kennung war eine mögliche Ursache; ohne konkrete Fehler-URL und Antwort ist die frühere Ursache nicht bestätigt. |
| OpenFreeMap-Stil direkt geladen | `map.setStyle("https://tiles.openfreemap.org/styles/liberty")` lädt den Stil direkt. Eine lokale Stil-JSON wird nicht mehr eingelesen; die zuvor verwendete Datei ist im aktuellen Git-Status nicht mehr vorhanden. |
| Startposition gesetzt | Die Kamera startet bei Magdeburg mit `LatLng(52.1205, 11.6276)`. Die Nutzerin hat Zoom `14.0` gewählt. |
| Hauptansicht verbunden | `MainActivity` ruft innerhalb von `FreeparkMDTheme` direkt `MapScreen()` auf. Die alte `Greeting`-Funktion samt Preview ist noch vorhanden, wird beim App-Start aber nicht mehr verwendet. |
| Kartenbedienung geprüft | Die Nutzerin bestätigt den Kartenlauf und die übrigen besprochenen Kartenprüfungen. Doppeltippen und die simulierte Zwei-Finger-Zoom-Geste wurden ausdrücklich bestätigt. Auf ihrem Mac funktionierte die Gestensimulation im Android-Emulator mit gedrückter Control-Taste. |
| Meldebutton ergänzt | Eine `Box` legt Karte und Button übereinander. Der Button trägt den Text `kostenloser Parkplatz melden`, liegt unten mittig und hat `40.dp` Abstand zum unteren Rand. Der Kommentar erläutert Überlagerung, Platz für Quellenangaben und die optische Anordnung. |
| Vorläufige Buttonreaktion ergänzt | Antippen zeigt den Toast `Meldefunktion folgt in Ticket07`. Es werden noch kein Standort ermittelt und keine Meldung gesendet. Die Nutzerin bestätigt, dass die besprochenen Buttonprüfungen funktionieren. |
| Quellenangaben geprüft | Die Nutzerin bestätigt das Informationssymbol der Kartenquellen. Der Button soll diese Anzeige nicht verdecken. |
| Dokumentation aktualisiert | Protokoll und Testübersicht anhand des Quellcodes und der Nutzerinnenrückmeldungen aktualisiert. Der Assistent hat bei diesen Aktualisierungen ausschließlich die Dokumentation bearbeitet und keine eigenen Build- oder Laufzeittests ausgeführt. |

## Ergebnis

Die Hauptansicht zeigt eine OpenFreeMap-Karte von Magdeburg mit Startzoom `14.0`. Verschieben und Zoomen funktionieren laut Nutzerinnenrückmeldung im Android-Emulator auf einem Mac. Ein sichtbarer Meldebutton ist eingebaut und zeigt beim Antippen den Hinweis auf Ticket07. Das Informationssymbol der Quellenangaben wurde bestätigt. Die Kartenkomponente enthält keinen Zugriff auf Meldungen oder das Backend.

Die wesentlichen sichtbaren Funktionen von Ticket04 sind damit umgesetzt und im verwendeten Emulator durch die Nutzerin erprobt. Für einen vollständigen Nachweis fehlen noch Emulatormodell und Android-/API-Version sowie die Abdeckung aller für NFA-08 vereinbarten Testumgebungen. Ein separates Buildprotokoll und ein ausdrücklich beschriebener Test mit gestopptem Backend liegen nicht vor. Ein früherer Buildversuch des Assistenten wurde vor der Kompilierung durch Wrapper-Ausführungsrecht bzw. Gradle-Cache-Zugriff gestoppt; er bewertet den aktuellen Stand nicht.

## Weitere Hinweise

- `onCreate(null)` stellt die Kartenposition nach Neuerstellung der Activity noch nicht wieder her. Diese zusätzliche Prüfung ist getrennt von den sichtbaren Ticketfunktionen offen.
- Der Funktionskommentar nennt noch einen Demostil; tatsächlich wird OpenFreeMap geladen. Der `Style`-Import ist inzwischen ungenutzt.
- Die Package-Deklaration von `MapScreen` enthält zusätzlich `.app`, der Dateiordner nicht. Der Import in `MainActivity` passt zur Deklaration; die Struktur kann später vereinheitlicht werden.

Hintergrund zum Anbieterwechsel: [OSM-Kachelrichtlinie](https://operations.osmfoundation.org/policies/tiles/) und [OpenFreeMap-Anleitung](https://openfreemap.org/quick_start/).
