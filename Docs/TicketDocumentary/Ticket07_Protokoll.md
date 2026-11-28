# Ticket07 – Aufbauprotokoll

Diese Doku hält die schrittweise Umsetzung von [Ticket07](../Tickets/Ticket07_Standort_und_Meldebutton.md) fest. Die Prüfungen und noch offenen Testfälle stehen in [Ticket07_Tests.md](Ticket07_Tests.md).

## Technischer Stand

Stand: 28.11.2026, Arbeitsbranch `Ticket07_Meldungen`. Die Android-App verwendet Kotlin, Jetpack Compose und MapLibre. `MainActivity.kt` ruft `MapScreen()` auf.

Die einmalige Standortabfrage mit 15 Sekunden Timeout und Messwertprüfung ist im Quelltext ergänzt. Die Standorterfassung und das Senden einer Parkplatzmeldung sind im Quelltext umgesetzt. Am 28.11.2026 zeigte die App im Emulator nach dem Melden „Parkmöglichkeit erfolgreich gemeldet“. Der Screenshot um 20:08:58 Uhr belegt die Erfolgsanzeige und die laufende Kartenansicht. Ein separater Datenbanknachweis und die Fehler-/Wiederholungstests stehen noch aus. Implementierung und vollständige Testabnahme werden deshalb getrennt ausgewiesen.

## Implementierung und Zweck

| Bestandteil | Funktion |
| --- | --- |
| Hauptmanifest | Deklariert Internet sowie genaue und ungefähre Standortberechtigung; keine Hintergrundstandortberechtigung. |
| `MapScreen.kt` | Fragt erst beim Melden Berechtigungen an. Verlangt genaue Freigabe, startet im Vordergrund die Abfrage und zeigt Ergebnisse als Toast. `isLocating` und `isSending` verhindern innerhalb der bestehenden Ansicht parallele Vorgänge. |
| `CurrentLocationProvider.kt` | Prüft Berechtigung und Standortdienste, bevorzugt GPS und verwendet andernfalls einen eingeschalteten Netzwerkanbieter. Fragt mit `LocationManagerCompat.getCurrentLocation(...)` einmalig einen Standort ab. |
| Timeout und Messwertprüfung | 15 Sekunden Wartezeit; endliche Koordinaten in geografischen Wertebereichen, vorhandene Genauigkeit von 0 bis einschließlich 50 Metern sowie Messwertalter von 0 bis einschließlich 30 Sekunden. Die Grenzwerte sind vorläufig. |
| `LocationResult` | Übergibt einen geeigneten Standort an `onSuccess(location)` oder einen Fehlertext an `onError(message)`. |
| `InstallationIdProvider.kt` | Erzeugt einmalig eine UUID und speichert sie unter `installation_id` in SharedPreferences. Weitere Aufrufe lesen dieselbe ID. |
| `ParkingReport.kt` | Enthält die unveränderlichen Werte `meldungId`, `installationId`, `breitengrad` und `laengengrad`. Eine neue Meldung erhält eine neue UUID als Meldungs-ID. |
| `PendingReportStore.kt` | Speichert die offene Meldung als JSON in SharedPreferences und lädt sie beim Aufbau der Ansicht. Bei einem erneuten Versuch werden die gespeicherten IDs und Koordinaten verwendet. |
| `ParkingReportApi.kt` | Sendet die vier Felder als JSON mit `POST /api/meldungen`. Netzwerkzugriff erfolgt in einem eigenen Thread, Rückmeldung über einen Handler auf dem Hauptthread. Verbindungs- und Lesezeitlimit: jeweils 10 Sekunden. |
| Debug-Manifest | `app/src/debug/AndroidManifest.xml` erlaubt HTTP für den lokalen Debug-Test. Das Hauptmanifest bleibt erhalten. Für den späteren Betrieb ist HTTPS gemäß API-Vertrag vorgesehen. |
| Lebenszyklus | `ON_PAUSE` und `onDispose` brechen die Standortabfrage ab. Die vorhandene Kartenbereinigung bleibt erhalten. Eine laufende Netzwerkübertragung wird dadurch nicht abgebrochen. |

## Ablauf beim Melden

1. Beim App-Start wird eine eventuell gespeicherte offene Meldung geladen; eine Standortabfrage startet noch nicht.
2. Beim Tippen auf den Meldebutton wird die genaue Berechtigung geprüft. Falls nötig werden genaue und ungefähre Berechtigung gemeinsam angefragt. Nur genaue Freigabe führt weiter.
3. Im Vordergrund prüft `startLocationReport()`, ob bereits gesucht oder gesendet wird. Ist eine offene Meldung vorhanden, wird diese erneut übertragen, ohne neue IDs oder Koordinaten zu erzeugen.
4. Für einen neuen Vorgang werden Standortdienste und Anbieter geprüft, ein Timeout geplant und ein Standort angefordert. Nur die noch aktive Abfrage verarbeitet die Antwort.
5. Nach bestandener Messwertprüfung werden Meldungs-ID, gespeicherte Installations-ID und Koordinaten zusammengeführt. Die Meldung wird lokal gespeichert und anschließend gesendet.
6. HTTP `200` oder `201` führt zur Erfolgsanzeige und zum Entfernen der offenen Meldung. Bei `400`, `409` oder `422` wird sie ebenfalls entfernt und eine Ablehnung mit HTTP-Status angezeigt.
7. Bei einem Verbindungsfehler oder sonstigen HTTP-Status bleibt die Meldung für einen erneuten Versuch erhalten. Wiederholt wird erst nach erneutem Tippen; es gibt keine automatische Sendeschleife.

## Lokale Testumgebung und beobachteter Erfolg

- Arbeitsbranch: `Ticket07_Meldungen`; genaue Commit-ID des ausgeführten App-Builds nicht protokolliert.
- Emulator: Pixel 10a, Android 17, API 37.0, laut Device Manager arm64; Android Studio auf macOS.
- Backend-HTTP-Profil: `http://localhost:5244`. Die Emulator-App verwendet `http://10.0.2.2:5244/api/meldungen`, um den Entwicklungsrechner zu erreichen.
- Backendstart aus dem Projektordner: `dotnet run --project Backend/Freepark.Api.csproj --launch-profile http`.
- In den Emulatorsteuerungen unter „Location“ wurde zum Einschalten des GPS-Signals und Setzen des Testpunkts `52.1205, 11.6276` angeleitet. Das Location-Fenster war im Screenshot um 20:07:42 Uhr sichtbar; der anschließend tatsächlich übertragene Zahlenwert wurde nicht separat ausgelesen.
- Der Screenshot um 20:08:58 Uhr zeigt die Karte und „Parkmöglichkeit erfolgreich gemeldet“. Der App-Code zeigt diesen Text nur bei HTTP `200` oder `201`. Welcher dieser beiden Status konkret ankam, wurde nicht aufgezeichnet.
- Zuvor meldete die Nutzerin eine Ablehnung mit „HTTP status 222“. Dieser Status passt nicht zum Ablehnungszweig des Codes; eine mögliche Verwechslung mit `422` wurde nicht durch einen Screenshot oder eine Backendantwort bestätigt. Eine konkrete Ursache wird daher nicht als nachgewiesen dokumentiert.

## Erklärung: Abbruchsignal und Timeout speichern

Für die spätere Standortabfrage werden innerhalb der Klasse zwei Variablen angelegt:

```kotlin
// Speichert später das Signal zum Abbrechen.
// Am Anfang gibt es noch kein Signal.
private var cancellationSignal: CancellationSignal? = null

// Speichert später die Aufgabe für den Timeout.
// Am Anfang gibt es noch keine Aufgabe.
private var timeoutTask: Runnable? = null
```

Die Bestandteile bedeuten:

- `private`: Die Variable kann nur innerhalb dieser Klasse verwendet werden.
- `var`: Ihr Inhalt darf später neu zugewiesen werden. Beim Start einer Abfrage wird etwas gespeichert; nach dem Beenden wird wieder `null` zugewiesen.
- `CancellationSignal`: Ein Objekt, über das eine Standortabfrage abgebrochen werden kann.
- `Runnable`: Eine Aufgabe, deren Code später ausgeführt werden kann. Hier soll sie nach Ablauf der Wartezeit die Abfrage beenden.
- `?` hinter dem Typ: Die Variable darf zusätzlich `null` enthalten.
- `= null`: Zu Beginn ist noch kein Objekt gespeichert. Es gibt noch kein Abbruchsignal beziehungsweise keine Timeout-Aufgabe.

`null` bedeutet hier „noch nichts vorhanden“. Es startet keine Abfrage und löst keinen Abbruch aus. Auch das Anlegen der Variablen plant noch keinen Timeout ein.

Die Variablen müssen vor ihrer Verwendung deklariert werden. Eine Zeile wie `val signal = cancellationSignal` liest lediglich eine bereits vorhandene Variable aus; sie legt `cancellationSignal` selbst nicht an.

Die einfachen `if`-Abfragen bleiben in `cancelLocationRequest()`. Dort prüfen sie, ob ein Signal oder eine Aufgabe vorhanden ist, bevor eine Aktion ausgeführt wird:

```kotlin
val currentSignal = cancellationSignal

if (currentSignal != null) {
    currentSignal.cancel()
}

cancellationSignal = null
```

`!= null` bedeutet „ist vorhanden“. Nur dann wird `cancel()` aufgerufen. Anschließend wird der gespeicherte Verweis mit `= null` geleert. Entsprechend entfernt `handler.removeCallbacks(currentTimeout)` eine vorhandene geplante Timeout-Aufgabe; danach wird `timeoutTask = null` gesetzt.

Die Variablendeklarationen stehen direkt innerhalb der Klasse. Die Abbruchaktionen stehen innerhalb der Funktion `cancelLocationRequest()`. Einzelne `if`-Anweisungen können in Kotlin nicht unmittelbar im Klassenkörper stehen. Für diesen Ablauf werden sie erst beim Aufruf der Abbruchfunktion benötigt.

Die Nutzerin hat das Einfügen der Variablen bestätigt. Diese Ergänzung erklärt ihre Bedeutung; sie bestätigt keinen Build oder Laufzeittest. Der App-Code wurde bei dieser Dokumentation nicht verändert.

## Erklärung: Ergebnisse über die Schnittstelle `LocationResult` weitergeben

Beim schrittweisen Ausbau wurde eine Schnittstelle (`interface`) namens `LocationResult` innerhalb von `CurrentLocationProvider` ergänzt. Sie beschreibt zwei Funktionen, die ein Empfänger des Standortergebnisses bereitstellen muss:

```kotlin
interface LocationResult {
    // Einen gefundenen Standort an den Empfänger übergeben.
    fun onSuccess(location: Location)

    // Einen Fehlertext an den Empfänger übergeben.
    fun onError(message: String)
}
```

Eine Schnittstelle ist hier eine Vereinbarung: Wer das Ergebnis empfangen möchte, stellt beide Funktionen bereit. Die Schnittstelle selbst legt noch nicht fest, was mit dem Standort oder Fehlertext passiert. Das wird später beim Aufruf aus der Oberfläche festgelegt, beispielsweise durch Anzeigen eines Hinweises.

Die Standortfunktion erhält dafür einen Parameter:

```kotlin
fun requestCurrentLocation(result: LocationResult) {
    // Hier folgen die Vorprüfungen und später die Standortabfrage.
}
```

`result` ist ein frei gewählter Parametername. `LocationResult` ist sein Typ. Der übergebene Empfänger besitzt die vereinbarten Funktionen `onSuccess` und `onError`. Innerhalb der Standortfunktion werden sie über `result` aufgerufen:

```kotlin
// Bei einem Fehler:
result.onError("Bitte Standort einschalten.")

// Später bei einem erfolgreich ermittelten Standort:
result.onSuccess(location)
```

Die beiden Zeilen sind Aufrufbeispiele für unterschiedliche Situationen; sie werden nicht einfach nacheinander ausgeführt. `location` steht im Erfolgsbeispiel für den später von Android gelieferten Standort. `onError(...)` allein genügt bei dieser Variante nicht: Der Aufruf muss `result.onError(...)` heißen, damit die Funktion des übergebenen Empfängers angesprochen wird.

Warum wird das benötigt? Die Standortsuche braucht Zeit und liefert ihr Ergebnis erst später. Wir geben deshalb vorher einen Empfänger mit, den die Standortfunktion bei Erfolg oder Fehler benachrichtigen kann. Dieses spätere Benachrichtigen wird auch Rückruf oder Callback genannt. Das Aufrufen von `onError` beendet die Standortfunktion nicht automatisch; zum sofortigen Abbrechen folgt in den Vorprüfungen ein `return`.

Zunächst wurde die kürzere Variante mit zwei Funktionsparametern erklärt:

```kotlin
onSuccess: (Location) -> Unit
onError: (String) -> Unit
```

Dabei bedeutet `(Location)`: Die übergebene Funktion erhält einen Standort. `(String)` bedeutet: Sie erhält einen Text. `Unit` bedeutet, dass sie keinen Ergebniswert zurückgibt. Die Schnittstellenvariante erfüllt denselben Zweck, verwendet aber ausdrücklich benannte Funktionen statt der zunächst ungewohnten Pfeilschreibweise. Sie benötigt mehr Zeilen und wurde für die schrittweise Erklärung gewählt.

## Erklärung: Standortantwort und Berechtigungsfehler behandeln

`LocationManagerCompat.getCurrentLocation(...)` fordert einmalig einen Standort an. Der Abschnitt `{ location -> ... }` beschreibt, was beim späteren Eintreffen des Ergebnisses ausgeführt wird. `location` ist der Name für das von Android gelieferte Ergebnis; ein anderer Name wie `standort` wäre ebenfalls möglich. Bei `null` wurde kein Standort geliefert.

Die Prüfung `if (cancellationSignal == signal)` muss den gesamten Ergebnisblock umschließen. Nur die noch aktive Abfrage darf einen Standort oder Fehler weitergeben. Steht hinter der Prüfung ohne geschweifte Klammern nur `cancelLocationRequest()`, ist lediglich dieser eine Aufruf bedingt; nachfolgende Ergebnisbehandlung würde auch für eine bereits abgebrochene Abfrage ausgeführt.

Der Timeout wird als Aufgabe mit `val timeout = Runnable { ... }` angelegt. Das speichert die Anweisungen für später. Erst `handler.postDelayed(timeout, timeoutMS)` plant die Ausführung nach der Wartezeit. Die Oberfläche wartet dabei nicht blockierend.

```kotlin
try {
    // Hier wird die Standortabfrage gestartet.
} catch (error: SecurityException) {
    cancelLocationRequest()
    result.onError("Bitte die Standortberechtigung prüfen.")
}
```

`try` bedeutet: Den enthaltenen Code versuchen auszuführen. `catch` bedeutet: Einen passenden Fehler auffangen und den Fehlerblock ausführen. `error` ist ein frei gewählter Name für das Fehlerobjekt. `SecurityException` ist die Fehlerart; beim Standortzugriff kann sie eine fehlende Berechtigung anzeigen. Andere Fehlerarten werden durch diesen Block nicht abgefangen.

Die Berechtigung wird bereits vor der Standortabfrage geprüft. Trotzdem könnte sie zwischen Prüfung und Zugriff entzogen werden. Der Fehlerblock beendet dann die Abfrage samt Timeout und gibt einen Hinweis weiter, statt diesen Berechtigungsfehler unbehandelt zu lassen.

## Erklärung: Zeitfunktion und Eigenschaft unterscheiden

```kotlin
val currentTime = SystemClock.elapsedRealtimeNanos()
val locationTime = location.elapsedRealtimeNanos
val time = currentTime - locationTime
```

Achte auf **`Realtime` mit kleinem `t`**. Beim zweiten Zugriff stehen **keine `()`**, weil wir dort eine Eigenschaft lesen.

- `SystemClock.elapsedRealtimeNanos()` ruft eine Funktion auf. Die runden Klammern gehören zum Funktionsaufruf. Sie liefert die aktuelle monotone Zeit seit dem Gerätestart in Nanosekunden.
- `location.elapsedRealtimeNanos` liest eine Eigenschaft des gefundenen Standorts. Sie enthält dessen Messzeit auf derselben Zeitbasis.
- Die Differenz `time` ergibt das Alter des Messwerts. 30 Sekunden entsprechen `30_000_000_000L` Nanosekunden. Ein negatives Alter wird ebenfalls abgelehnt. Änderungen der normalen Uhrzeit beeinflussen diese Altersberechnung nicht.

## Erklärung: Lokale Ergebnisklasse und Aufräumen

Die benannte Klasse innerhalb von `startLocationReport()` ist eine lokale Klasse. Sie stellt die von `CurrentLocationProvider.LocationResult` vorgegebenen Funktionen `onSuccess` und `onError` bereit. `override` kennzeichnet die Umsetzung dieser vorgegebenen Funktionen. Die Klasse kann den umgebenden `context` für Toasts verwenden.

Zuerst endet die Klassendefinition mit `}`. Erst danach folgen das Erstellen des Empfängers und der Start der Abfrage. Der Klassenname muss an beiden Stellen übereinstimmen, beispielsweise:

```kotlin
val result = StandortResult()
locationProvider.requestCurrentLocation(result)
```

Bei `ON_PAUSE` wird die laufende Abfrage abgebrochen. Beim Entfernen der Ansicht wird ebenfalls aufgeräumt. **Nach `onDispose {` wird nichts gelöscht:** Der zusätzliche Aufruf steht vor der vorhandenen Kartenbereinigung:

```kotlin
onDispose {
    locationProvider.cancelLocationRequest()
    lifecycle.removeObserver(observer)

    if (lifecycle.currentState.isAtLeast(Lifecycle.State.RESUMED)) {
        mapView.onPause()
    }
    if (lifecycle.currentState.isAtLeast(Lifecycle.State.STARTED)) {
        mapView.onStop()
    }
    mapView.onDestroy()
}
```

## Erklärung: Übertragung und gespeicherte Wiederholung

`JSONObject` ordnet den vier Meldungswerten die vereinbarten JSON-Feldnamen zu. Koordinaten werden als Zahlen übertragen. `UUID.randomUUID().toString()` erzeugt eine zufällige technische ID. Die Installations-ID bleibt bei normalen App-Neustarts gespeichert; die Meldungs-ID wird nur für einen neuen Vorgang erzeugt.

SharedPreferences ist ein lokaler Speicher für kleine Einstellungen. `getString(...)` liest einen gespeicherten Text, `putString(...)` bereitet eine Speicherung vor und `apply()` übernimmt die Änderung im Speicher und schreibt sie asynchron auf das Gerät. Deshalb ist das unmittelbare dauerhafte Schreiben vor dem Netzwerkstart nicht synchron bestätigt. Ein erzwungener Prozessabbruch genau während des Schreibens wurde nicht geprüft.

`Runnable { ... }` beschreibt eine Aufgabe. `Thread(task).start()` führt die Übertragung außerhalb des Hauptthreads aus. `handler.post { ... }` führt die Ergebnisbehandlung wieder auf dem Hauptthread aus. `IOException` wird als Verbindungsfehler behandelt. `finally` schließt den Ausgabestrom beziehungsweise die Verbindung auch bei einem Fehler.

`pendingReport` enthält die noch unbestätigte Meldung. Bei Wiederholung wird dasselbe Objekt beziehungsweise der wieder geladene Inhalt gesendet. Bei Erfolg oder ausdrücklicher Ablehnung werden Arbeitsspeicher und lokale Ablage geleert. `remember` allein überlebt keinen App-Neustart; dafür ist `PendingReportStore` zuständig.

## Ergebnis und verbleibende Abnahme

Der normale Meldeablauf ist implementiert und die Erfolgsanzeige auf dem Emulator ist durch den Nutzerinnen-Screenshot bestätigt. Die früher dokumentierten Namensfehler sind im zuletzt gelesenen Code korrigiert. Der Assistent hat keinen eigenen Android-Build und keine automatisierten Tests ausgeführt; ein separates Buildprotokoll liegt nicht vor.

Noch nicht bestätigt sind Ablehnungsfälle, Timeout und Qualitätsgrenzen, Abbruch im Hintergrund, stabile Installations-ID nach Neustart sowie die unveränderte Wiederholung einer offenen Meldung einschließlich Datenbankvergleich. Einzelheiten stehen im [Testprotokoll](Ticket07_Tests.md). Ohne diese Nachweise wird keine vollständige Testabnahme behauptet.

Die HTTP-Adresse ist eine lokale Emulator-Konfiguration. HTTPS, die vollständige Status-/Fehleranzeige aus Ticket13 und die serverseitige Duplikatbehandlung aus Ticket09 sind davon getrennt. Der Client wertet aktuell den HTTP-Status aus, nicht die JSON-Antwortdetails. Die Neustart-/Activity-Neuerstellungsfälle während einer laufenden Übertragung sind noch nicht geprüft. Beschädigte gespeicherte JSON-Daten werden bislang nicht gesondert behandelt.

Für diese Dokumentationsaktualisierung wurden ausschließlich Markdown-Dateien geändert. App-Code, Backend und Datenbank blieben unverändert.
