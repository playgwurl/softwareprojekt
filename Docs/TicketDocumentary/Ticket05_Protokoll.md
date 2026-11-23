# Ticket05 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte bei der Umsetzung der API zum Prüfen und Speichern einer Parkplatzmeldung tatsächlich durchgeführt und geprüft wurden. Gelöst wird [Ticket05](../Tickets/Ticket05_API_Meldung_anlegen.md).

Die einzelnen Prüffälle stehen in [Ticket05 – Tests](Ticket05_Tests.md).

## Technischer Stand

Das Backend verwendet ASP.NET Core mit Zielplattform `net8.0` und SQLite. `Program.cs` initialisiert die Datenbank und stellt den technischen Prüf-Endpunkt `GET /` bereit. Der fachliche Endpunkt `POST /api/meldungen` liest JSON ein, validiert die Eingaben, prüft das Stadtgebiet und speichert zulässige Meldungen über das Repository. Die Feldnamen und Antwortformate sind im [API-Vertrag](Ticket02_Schnittstellen.md) festgelegt.

## Implementierung und Zweck

| Bestandteil                                           | Funktion und Zweck                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| ----------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Backend/Models/CreateParkingReportRequest.cs`      | Beschreibt die eingehenden Daten einer Parkplatzmeldung: Meldungs-ID, Installations-ID, Breitengrad und Längengrad. Der Zeitstempel wird beim Speichern serverseitig erzeugt.                                                                                                                                                                                                                                                                                          |
| Nullable Eigenschaften                                | `string?` und `double?` erlauben die Darstellung fehlender Werte. Bei Koordinaten kann dadurch ein fehlender Wert vom gültigen Zahlenwert `0` unterschieden werden.                                                                                                                                                                                                                                                                                              |
| `[Required]`                                        | Kennzeichnet beide IDs und beide Koordinaten als Pflichtfelder. Fehlende Werte sowie leere oder ausschließlich aus Leerzeichen bestehende IDs werden abgelehnt.                                                                                                                                                                                                                                                                                                        |
| `[Range]`                                           | Begrenzt den Breitengrad auf −90 bis 90 und den Längengrad auf −180 bis 180. Die geografischen Wertebereiche ersetzen keine Stadtgebietsprüfung.                                                                                                                                                                                                                                                                                                                    |
| `[JsonPropertyName]`                                | Ordnet C#-Eigenschaften den vereinbarten JSON-Feldnamen `meldungId`, `installationId`, `breitengrad` und `laengengrad` zu.                                                                                                                                                                                                                                                                                                                                      |
| `JsonNumberHandling.Strict`                         | Stellt an den Koordinatenfeldern sicher, dass JSON-Zahlen statt Zeichenketten eingelesen werden.                                                                                                                                                                                                                                                                                                                                                                        |
| `IValidatableObject.Validate`                       | Ergänzt die Attributprüfungen um die UUID-Prüfung beider IDs. `Guid.TryParseExact` mit Format `"D"` prüft die Schreibweise mit Bindestrichen; `Guid.Empty` wird abgelehnt. `yield return` liefert Fehler mit Zuordnung zur betroffenen Eigenschaft.                                                                                                                                                                                                         |
| `Backend/Validation/ParkingReportValidator.cs`      | Erstellt mit `new ValidationContext(request)` den Validierungskontext und ruft `Validator.TryValidateObject` auf. `validateAllProperties: true` berücksichtigt alle Validierungsattribute der Eigenschaften. Wenn die Attributprüfungen erfolgreich sind, wird zusätzlich `IValidatableObject.Validate` aufgerufen. Die gefundenen Fehler werden als Liste zurückgegeben. `Validator` ist eine .NET-Klasse aus `System.ComponentModel.DataAnnotations`. |
| `Freepark.Api.Tests/ParkingReportValidatorTests.cs` | 25 Testfälle prüfen gültige Eingaben, UUIDs beider IDs, fehlende Pflichtfelder, leere IDs, Koordinatenbereiche, Grenzwerte, `0`, JSON-Zuordnung und die Ablehnung von Koordinaten als Zeichenketten.                                                                                                                                                                                                                                                               |
| `Backend/Validation/CityBoundaryVlidator.cs`        | Enthält die Klasse `CityBoundaryValidator`. Sie lädt das Magdeburger Polygon einmalig und prüft Standorte mit dem Strahlverfahren. Kantenpunkte werden mit einer numerischen Toleranz von `1e-10` Grad akzeptiert.                                                                                                                                                                                                                                               |
| `Freepark.Api.Tests/CityBoundaryValidatorTests.cs`  | Neun Testfälle: sieben an einem künstlichen Quadrat einschließlich Kanten und Ecke sowie zwei Standorte mit der eingebundenen Magdeburg-Datei.                                                                                                                                                                                                                                                                                                                       |
| `Backend/Freepark.Api.csproj`                       | Kopiert `data/magdeburg_simplify0.geojson` mit `PreserveNewest` in Build- und Publish-Ausgabe.                                                                                                                                                                                                                                                                                                                                                                      |
| Dependency Injection                                  | Datenbank, Repository und Stadtgrenzenprüfung sind als Singleton registriert. Die Grenzdatei wird beim Start geladen.                                                                                                                                                                                                                                                                                                                                                  |
| `Backend/Program.cs`: `CreateReport`              | Liest den Body mit `ReadFromJsonAsync`, prüft Pflichtfelder und Validierungsregeln, danach das Stadtgebiet. Erst nach erfolgreichem `Insert` folgt `201` mit Meldungs-ID, Status und UTC-Zeitstempel.                                                                                                                                                                                                                                                            |
| Fehlerbehandlung                                      | Ungültige Eingaben und `JsonException` liefern `400 UNGUELTIGE_DATEN`, Außenpunkte `422 AUSSERHALB_STADTGEBIET`, SQLite-Fehler `500 INTERNER_FEHLER`. Antworten enthalten `fehlercode` und `nachricht`; technische SQLite-Details werden nur protokolliert.                                                                                                                                                                                               |
| Gesamttestlauf                                        | `dotnet test Freepark.sln --no-restore`: 40 erfolgreich, 0 fehlgeschlagen, 0 übersprungen; davon 25 Eingabe-/JSON-, 9 Stadtgrenzen- und 6 Repository-Testfälle.                                                                                                                                                                                                                                                                                                     |

## Erläuterungen zur Validierung

### `IValidatableObject`

`IValidatableObject` ist ein **Interface**, also eine Vorgabe für die Klasse. Es verlangt, dass die Klasse eine bestimmte Methode bereitstellt: `Validate`.

Die verlangte Methodensignatur lautet:

```csharp
public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
```

Die Großschreibung ist wichtig: C# unterscheidet `Validate` und `validate`. Nur `Validate` erfüllt diese Vorgabe des Interfaces.

### `IEnumerable<ValidationResult>`

Die Methode kann mehrere Validierungsergebnisse liefern. Für jeden gefundenen Fehler wird ein Ergebnis geliefert. Mit `yield return new ValidationResult(...)` wird jeweils ein Fehler ausgegeben. Wenn keine Fehler gefunden werden, bleibt die Ergebnisfolge leer.

### `ValidationContext validationContext`

Dieser Parameter enthält Informationen zur laufenden Validierung, bspw. das geprüfte Objekt. Die UUID-Prüfung benötigt diese Informationen nicht, aber das Interface verlangt den Parameter. `ValidationContext` ist der Typ und `validationContext` der frei wählbare Parametername.

### `!Guid.TryParseExact(...)`

`Guid.TryParseExact(...)` versucht, eine Zeichenkette im angegebenen Format in einen `Guid` umzuwandeln. Die Methode liefert `true`, wenn die Umwandlung erfolgreich ist, andernfalls `false`. Das vorangestellte `!` kehrt diesen Wahrheitswert um.

```csharp
!Guid.TryParseExact(ReportId, "D", out var reportId)
```

Dieser Ausdruck bedeutet: **Die Umwandlung ist fehlgeschlagen.** Das Format `"D"` verlangt die UUID-Schreibweise mit Bindestrichen, beispielsweise `2c71a0a8-6826-4f63-a838-1edc529cb240`. Bei Erfolg enthält `reportId` den umgewandelten Wert.

Die zusätzliche Prüfung `reportId == Guid.Empty` erkennt eine UUID, die nur aus Nullen besteht. Sie lässt sich zwar umwandeln, wird aber vom Repository nicht als Meldungs- oder Installations-ID akzeptiert. Mit `||` werden beide Ablehnungsgründe verbunden: ungültiges Format **oder** leere UUID.

### `JsonNumberHandling.Strict`

**`Strict` verlangt, dass die App echte JSON-Zahlen sendet.** Für Koordinaten bedeutet das:

```json
{ "breitengrad": 52.1205 }
```

Eine Zahl in Anführungszeichen ist dagegen eine JSON-Zeichenkette und wird mit dieser Einstellung für ein Zahlenfeld abgelehnt:

```json
{ "breitengrad": "52.1205" }
```

`[JsonNumberHandling(JsonNumberHandling.Strict)]` gehört deshalb an die numerischen Koordinatenfelder `Latitude` und `Longitude`. Die IDs bleiben JSON-Zeichenketten; ihre Gültigkeit wird mit der UUID-Prüfung geprüft. `Strict` prüft den JSON-Datentyp, während `[Range]` anschließend den zulässigen Zahlenbereich prüft.

JSON-Zuordnung und die Ablehnung von Koordinaten als Zeichenketten sind durch automatisierte Tests bestätigt; der Zeichenkettenfall wurde zusätzlich über HTTP geprüft.

## Erläuterungen zu den Validator-Tests

### `sealed`

`sealed` bedeutet bei einer Klasse: Andere Klassen können nicht von ihr erben.

### `[Fact]`

`[Fact]` kennzeichnet in xUnit eine Testmethode mit einem festen Testfall.

### `void`

`void` bedeutet, dass die Methode keinen Wert zurückgibt. Ob der Test erfolgreich ist, wird durch die späteren `Assert`-Prüfungen festgestellt. Schlägt eine solche Prüfung fehl, meldet xUnit den Test als fehlgeschlagen. Auch eine unbehandelte Ausnahme lässt den Test fehlschlagen.

### `Guid.NewGuid().ToString("D")`

- `Guid.NewGuid()` erzeugt eine neue UUID.
- `.ToString("D")` wandelt sie in Text mit Bindestrichen um, z.B. `2c71a0a8-6826-4f63-a838-1edc529cb240`.

So erhalten die Tests gültige IDs im vereinbarten Format.

### `Assert.Contains` und die Lambda-Funktion

```csharp
Assert.Contains(errors,
    error => error.MemberNames.Contains(nameof(request.ReportId)));
```

Diese Prüfung fragt: **Gibt es in `errors` mindestens einen Fehler, der zur Eigenschaft `ReportId` gehört?** Wenn kein passender Fehler vorhanden ist, schlägt der Test fehl.

`error => error.MemberNames.Contains(nameof(request.ReportId))` ist eine **Lambda-Funktion**, also eine kleine Funktion ohne eigenen Methodennamen. Sie bedeutet:

> Nimm einen einzelnen Fehler, nenne ihn `error` und prüfe die Bedingung rechts vom Pfeil.

`MemberNames` enthält die Namen der Eigenschaften, denen der Validierungsfehler zugeordnet ist. `nameof(request.ReportId)` liefert den Eigenschaftsnamen als Zeichenkette `"ReportId"`. Das innere `Contains` prüft, ob dieser Name enthalten ist. Das äußere `Assert.Contains` prüft, ob mindestens ein Fehler diese Bedingung erfüllt.

Die erfolgreiche Ausführung der 25 Eingabe-/JSON-Testfälle ist durch die Testausgabe bestätigt; Einzelheiten stehen in der Testdokumentation.

### JSON-Text in ein Request-Objekt umwandeln

```csharp
var request = JsonSerializer.Deserialize<CreateParkingReportRequest>(
    json,
    new JsonSerializerOptions(JsonSerializerDefaults.Web)
);
```

Dieser Aufruf bedeutet: **Lies den JSON-Text und erstelle daraus ein Objekt vom Typ `CreateParkingReportRequest`.** Das Ergebnis wird in `request` gespeichert.

- `JsonSerializer` stellt Funktionen zur Umwandlung zwischen JSON und C#-Objekten bereit.
- `Deserialize` wandelt JSON-Text in ein C#-Objekt um.
- `<CreateParkingReportRequest>` gibt an, welcher Objekttyp entstehen soll.
- `json` ist der einzulesende Text.
- `new JsonSerializerOptions(...)` erstellt die Einstellungen für die Umwandlung.
- `JsonSerializerDefaults.Web` verwendet die üblichen Web-Voreinstellungen von `System.Text.Json`.

Im Test wird damit geprüft, ob die vereinbarten JSON-Feldnamen den richtigen Eigenschaften des Request-Modells zugeordnet werden. Der zugehörige JSON-Test wurde erfolgreich ausgeführt.

## Erläuterungen zum Laden der Stadtgrenze

- `using var document = JsonDocument.Parse(json)` sorgt dafür, dass die vom Dokument verwendeten Ressourcen beim Verlassen des Konstruktors freigegeben werden. Dafür wird automatisch `Dispose()` aufgerufen, auch wenn der Konstruktor durch eine Ausnahme verlassen wird.
- `RootElement` bezeichnet das äußerste JSON-Element. Von dort werden die enthaltenen Eigenschaften wie `features` ausgelesen.
- `AGS` steht für **Amtlicher Gemeindeschlüssel**. Der Code erwartet den Schlüssel `15003000` für Magdeburg, damit nicht versehentlich die Grenze einer anderen Gemeinde verwendet wird.

## Temporärer Dateipfad im Stadtgrenzen-Test

```csharp
var filePath = Path.Combine(
    Path.GetTempPath(),
    $"freepark-boundary-{Guid.NewGuid():N}.geojson");
```

Dieser Ausdruck erstellt einen Pfad für eine temporäre Testdatei. Die Datei selbst wird erst durch `File.WriteAllText` angelegt.

- `Path.GetTempPath()` liefert den Pfad zum temporären Ordner.
- `Guid.NewGuid()` erzeugt eine neue UUID für einen praktisch eindeutigen Dateinamen.
- `:N` formatiert die UUID ohne Bindestriche.
- `$"..."` erlaubt, Ausdrücke in `{...}` in den Text einzusetzen.
- `Path.Combine(...)` verbindet Ordnerpfad und Dateinamen mit dem passenden Pfadtrenner.

## Grenzdaten und Behandlung von Grenzpunkten

- Verwendete Datei: `Backend/data/magdeburg_simplify0.geojson`, Exportoption Simplify 0; 405 Koordinatenpunkte in einem geschlossenen Außenring, keine Löcher. Koordinaten in CRS84: Längengrad vor Breitengrad. Gemeindeschlüssel: `15003000`.
- Quelle: [OpenDataLab GeoJSON Utilities](https://opendatalab.de/projects/geojson-utilities/). Zeigt für Simplify 0 eine Konvertierung ohne zusätzlichen Simplify-Schritt.
- Entscheidung für die Implementierung: Punkte auf der Polygonkante oder einem Eckpunkt gelten als innerhalb. Die numerische Toleranz beträgt `1e-10` Grad; sie ist kein geografischer Freigaberadius. Die Quadrat-Tests decken diese Regel ab.
- Unterstützt wird genau ein Polygon mit einem Außenring. Weitere Ringe sind bei GeoJSON Löcher. Solche Polygone sind grundsätzlich gültig, werden von dieser Implementierung aber nicht unterstützt und beim Laden abgelehnt. Gleiches gilt für MultiPolygone.

## HTTP-Verhalten und Speicherung

- Mit GET / wurde geprüft, ob das Backend erreichbar ist.
- Die POST-Tests wurden über HTTP durchgeführt.
- Port 7244 wurde ausdrücklich angegeben.
- Das vorhandene HTTPS-Startprofil verwendet Port 7247.
- Folgende Antworten wurden manuell bestätigt:
  - 201: Eine gültige neue Meldung wurde gespeichert.
  - 422: Der Standort liegt außerhalb des Stadtgebiets.
  - 400: Die Installations-ID fehlt, das JSON ist fehlerhaft oder eine Koordinate wurde als Zeichenkette gesendet.
- SQLite-Abfragen bestätigen: Die gültige Meldung wurde gespeichert. Für die getesteten abgelehnten Anfragen wurden keine Einträge angelegt.
- Nach einem Backend-Neustart war die Meldung mit ihrem ursprünglichen Zeitstempel weiterhin vorhanden.
- Eine erneute Anfrage mit derselben Meldungs-ID verursacht aktuell einen SQLite-Konflikt und liefert 500 INTERNER_FEHLER.
- Damit wurde die Behandlung eines SQLite-Fehlers bestätigt. Die vereinbarte Duplikatbehandlung fehlt noch.
- Die Duplikatbehandlung folgt in Ticket09.
- Die Radiusprüfung folgt in Ticket10.

## Lokales HTTPS

```bash
dotnet dev-certs https --check
dotnet dev-certs https --trust
dotnet run --project Backend/Freepark.Api.csproj --no-launch-profile --urls https://localhost:7244
curl -i https://localhost:7244/
```

## Ergebnis und verbleibende Abnahme

Neuanlage, Eingabeprüfung, Polygonprüfung, gekapselte Speicherung und einheitliche JSON-Fehlerantworten sind umgesetzt.

Die 40 vorhandenen automatisierten Tests bestehen und die dokumentierten HTTP- und Datenbankprüfungen sind erfolgreich.
