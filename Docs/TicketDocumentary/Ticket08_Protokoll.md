# Ticket08 – Protokoll

- Ausgangsstand: `Marker_Ticket08`, Commit `c6a55e1`.
- Grundlage geprüft: Karte und Abruf-API vorhanden; Abruf und Marker fehlen im Android-Client.
- `loadReports()` im API-Client ergänzt: Meldungen per GET abrufen und als Liste von `MapReport` einlesen.
- Hintergrundabruf mit Fehlerbehandlung ergänzt; Ergebnisse auf den Hauptthread zurückgegeben.
- `ReportController` verwaltet Meldungen, Ladezustand und Fehler; veraltete Abrufantworten werden ignoriert.
- `MapScreen` mit Startabruf, Ladehinweis und Aktualisieren-Button verbunden.
- GeoJSON-Umwandlung und rote Meldungspunkte über `CircleLayer` angebunden; Laufzeitprüfung offen.

## Technische Entscheidung / Präsentationsnotiz

- Vorlage: [MapLibre – Circle Layer (with Clustering)](https://maplibre.org/maplibre-native/android/examples/styling/circle-layer/).
- Gewählt: `GeoJsonSource` für Meldungspositionen, `CircleLayer` für sichtbare Kartenpunkte.
- Grund: Daten und Darstellung getrennt: Meldungen aktualisierbar, ohne Karte neu aufzubauen.
- Anpassung: nutzung eigener API-Daten 
- Präsentation: Beispiel als Fremdquelle kennzeichnen und unsere Anpassung erklären, kein Nachweis unserer Implementierung -> Inspiration für unsere Lösung.
- Vormerkung für Abschlusspräsentation: MapLibre-Beispiel/Demo zeigen und technische Entscheidung sowie eigene Anpassungen erklären.

## Nutzertest – Gemeinschaftliche Meldungen ansehen (TC-UC1 / Ticket08)

- Testebene: Systemtest; Black-Box anhand sichtbarer Interaktion.
- Bezug: FA-01, FA-02, NFA-02, NFA-03.
- Vorbereitung: isolierte Testdatenbank; erreichbares Backend; Emulator oder Android-Gerät mit Internet.
- Testdaten: fremde Installation A meldet bei `52.1205, 11.6276`; zweite Meldung bei `52.1215, 11.6286` erst für die Aktualisierung hinzufügen.
- Testinstallation B: keine eigene Meldung; Standortberechtigung nicht erteilt.
- Je Fall dokumentieren: Datum, Commit/lokale Änderungen, Android-Version, Gerät, Backend-Adresse, beobachtetes Ergebnis und Beleg.

| Fall | Nutzeraktion / Vorbereitung | Erwartetes Ergebnis | Status |
|---|---|---|---|
| Erstes Öffnen | App als B öffnen, ohne eine Meldung abzugeben. | Automatischer Abruf; roter Punkt am ersten Teststandort; keine Standortfreigabe erforderlich. | Passt |
| Karte bedienen | Karte verschieben und zoomen. | Punkte bleiben geografisch korrekt positioniert; Karte reagiert. | passt |
| Aktualisieren | Zweite fremde Meldung bereitstellen; Kartenausschnitt ändern; „Aktualisieren“ drücken. | Beide Punkte sichtbar; Zoom und Kartenausschnitt unverändert. | passt |
| Mehrfach tippen | Bei verzögertem Abruf mehrfach „Aktualisieren“ antippen. | Button während Abruf deaktiviert; keine mehrfach angehängten Punkte; danach wieder bedienbar. | passt |
| Leere Liste | Backend auf leere isolierte Testdatenbank umstellen; aktualisieren. | Vorhandene Meldungspunkte verschwinden; Karte bleibt nutzbar; kein Fehlerhinweis. | Offen |
| Abruffehler | Zunächst Punkte laden; Backend stoppen; aktualisieren. | Ladezustand endet nach Fehler/Timeout; Hinweis und „Erneut versuchen“; bisherige Punkte bleiben sichtbar. | Offen |
| Wiederherstellung | Backend starten; „Erneut versuchen“ drücken. | Abruf gelingt ohne App-Neustart; Fehlerhinweis verschwindet; aktuelle Punkte erscheinen. | Offen |
| Langsamer Abruf | Antwort kontrolliert verzögern; währenddessen verschieben und zoomen. | Ladehinweis sichtbar; Karte bleibt bedienbar. | Offen |

## Weitere Prüfungen in Android Studio mit Emulator / Gerät

- [ ] App ohne Standortberechtigung kalt starten; Markerabruf funktioniert.
- [ ] Abruf vor Kartenstil und Kartenstil vor Abruf fertig werden lassen; beide Reihenfolgen zeigen Punkte. **?????**
- [ ] Während Abruf in Hintergrund wechseln und zurückkehren, keine Abstürze oder dauerhaft blockierte Aktualisierung.
- [ ] Während Abruf Activity neu erstellen, z. B. durch Rotation; keine Zugriffe auf zerstörte Karte, aktueller Abruf funktioniert.
- [ ] Backend schon vor App-Start nicht erreichbar; später erneut versuchen. **?????**
- [ ] HTTP-500 und ungültige JSON-Antwort mit kontrollierter Testantwort prüfen; Fehler statt leerer Erfolgsliste. **??????**
- [ ] Meldeablauf aus Ticket07 prüfen; nach erfolgreichem Melden „Aktualisieren“ drücken und neuen Punkt kontrollieren.
- [ ] Bei stabiler Verbindung Abrufdauer messen; vorläufiges Ziel höchstens 2 Sekunden (NFA-02).
- [ ] Logcat auf Abstürze und Karten-/Lebenszyklusfehler prüfen; Screenshots als Beleg sichern. **??????**


### Build- und Testcommands

Im Repository-Ordner starten:

```powershell
dotnet test .\Freepark.Api.Tests\Freepark.Api.Tests.csproj --verbosity normal
```

In den Android-Ordner wechseln und Debug-App bauen:

```powershell
cd .\Android-App
.\gradlew.bat :app:assembleDebug --console=plain
```

Lokale Unit-Tests ausführen:

```powershell
.\gradlew.bat :app:testDebugUnitTest --console=plain
```

Android-Lint ausführen:

```powershell
.\gradlew.bat :app:lintDebug --console=plain
```

### Ergebnisstand

- Alle aufgeführten Build- und Testcommands verliefen erfolgreich 
- Grundfunktion ist gewärhleistet. Es müssen noch Backendtests vollzogen werden.