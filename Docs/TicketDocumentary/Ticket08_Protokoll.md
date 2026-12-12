# Ticket08 – Protokoll

- Ausgangsstand: `Marker_Ticket08`, Commit `c6a55e1`.
- Grundlage geprüft: Karte und Abruf-API vorhanden; Abruf und Marker fehlen im Android-Client.
- `loadReports()` im API-Client ergänzt: Meldungen per GET abrufen und als Liste von `MapReport` einlesen.
- Hintergrundabruf mit Fehlerbehandlung ergänzt; Ergebnisse auf den Hauptthread zurückgegeben.
- `ReportController` verwaltet Meldungen, Ladezustand und Fehler; veraltete Abrufantworten werden ignoriert.
- `MapScreen` mit Startabruf, Ladehinweis und Aktualisieren-Button verbunden.
- GeoJSON-Umwandlung und rote Meldungspunkte über `CircleLayer` angebunden. Die Anzeige fremder und eigener Meldungen wurde im Emulator geprüft.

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
| Leere Liste | Backend auf leere isolierte Testdatenbank umstellen; aktualisieren. | Vorhandene Meldungspunkte verschwinden; Karte bleibt nutzbar; kein Fehlerhinweis. | [Ticket17][rundt] |
| Abruffehler | Zunächst Punkte laden; Backend stoppen; aktualisieren. | Ladezustand endet nach Fehler/Timeout; Hinweis und „Erneut versuchen“; bisherige Punkte bleiben sichtbar. | [Ticket17][rundt] |
| Wiederherstellung | Backend starten; „Erneut versuchen“ drücken. | Abruf gelingt ohne App-Neustart; Fehlerhinweis verschwindet; aktuelle Punkte erscheinen. | [Ticket17][rundt] |
| Langsamer Abruf | Antwort kontrolliert verzögern; währenddessen verschieben und zoomen. | Ladehinweis sichtbar; Karte bleibt bedienbar. | [Ticket17][rundt] |

## Weitere Prüfungen in Android Studio mit Emulator / Gerät

- Kaltstart ohne Standortberechtigung im Pixel-4a-Emulator (Android 15) geprüft. Der fremde Marker am Hasselbachplatz wurde automatisch geladen.
- Nach erfolgreicher Übermittlung einer Position in Magdeburg war der eigene Punkt beim erneuten Öffnen sichtbar. Eine Position außerhalb der Stadt wurde mit HTTP 422 abgelehnt.

Die übrigen Prüfungen werden in [Ticket17 – Refactoring & Tests (RundT)][rundt] weitergeführt:

- Abruf und Kartenstil in beiden Reihenfolgen fertig werden lassen und die Marker prüfen.
- Während eines Abrufs in den Hintergrund wechseln und zurückkehren. Die Karte und der Aktualisieren-Button bleiben bedienbar.
- Während des Abrufs die Activity beispielsweise durch Rotation neu erstellen. Den neuen Abruf und Logcat auf Zugriffe auf die zerstörte Kartenansicht prüfen.
- Mit unerreichbarem Backend kalt starten und nach dem Backend-Start erneut abrufen.
- HTTP 500 und ungültiges JSON kontrolliert auslösen. In beiden Fällen muss ein Abruffehler erscheinen.
- Nach einer erfolgreichen Meldung ohne App-Neustart auf „Aktualisieren“ tippen und den neuen Punkt an der übermittelten GPS-Position prüfen.
- Die Antwortzeit des Backends für `GET /api/meldungen` und die Reaktion der Kartenoberfläche bei normaler und verzögerter Antwort prüfen. Vorläufiges Ziel bei stabiler Verbindung: höchstens zwei Sekunden für den Abruf (NFA-02).
- Logcat auf Abstürze und Karten- oder Lebenszyklusfehler prüfen. Screenshots oder Testausgaben als Beleg sichern.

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

- Die Grundfunktion wurde im Emulator mit einer isolierten Testdatenbank geprüft. Fremde und eigene Meldungen waren als rote Punkte sichtbar.
- Die aufgeführten Build- und Testbefehle waren laut bisherigem Protokoll erfolgreich. Ein dokumentierter Lauf der Backend-Tests mit Commit und Ergebnis sowie die ausstehenden Laufzeit- und Performanceprüfungen folgen in [Ticket17][rundt].

[rundt]: ../Tickets/Ticket17_Refactoring_und_Tests.md
