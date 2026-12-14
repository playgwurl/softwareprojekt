# Ticket12 - Gemeinschaftliche Anzeige

**Teststand:** Branch `Integration_Ticket12`, Commit `8d13902`.

**Testumgebung:** Lokales ASP.NET-Core-Backend mit separater SQLite-Testdatenbank und zwei Android-Emulatoren „Medium Phone“ und „Medium Phone 2“ mit API 37. Die App erreichte das Backend über `http://10.0.2.2:5244/api/meldungen`.

###  Hotspot-Darstellung beim Zoomen

![1797250261047](image/Ticket12_Tests/1797250261047.jpg) ![1797250346415](image/Ticket12_Tests/1797250346415.jpg)

**Meldungen beim Hineinzoomen:** Beim Hineinzoomen werden die Meldungen als rote Punkte dargestellt. Zwei Punkte sind sichtbar. Zwei der drei Meldungen liegen am selben Standort und ihre Punkte überlagern sich.

**Cluster beim Herauszoomen:** Beim Herauszoomen werden die nahen Meldungen zu einem Cluster zusammengefasst. Die Zahl 3 zeigt, dass der Cluster drei Meldungen enthält.

**Ergebnis:** Bestanden.

### Meldung erstellen und auf der Karte anzeigen

![API-Antwort mit der ersten Meldung](image/Ticket12_Tests/DataBase1.jpg)

**Durchführung:** Auf Emulator 1 wurde am Standort etwa `52.12050, 11.62760` eine Meldung erstellt. Danach wurden die Karte aktualisiert und die Meldungen über die API abgerufen.

**Beobachtung:** Die App bestätigte die Meldung. Auf der Karte erschien ein roter Punkt und die API lieferte eine Meldung mit passenden Koordinaten und Zeitstempel. Der Screenshot zeigt die API-Antwort nach der ersten Meldung.

**Ergebnis:** Bestanden.

### Gemeinschaftliche Anzeige und Vergleich der Emulatoren

![Cluster auf Emulator 1](image/Ticket12_Tests/1797250261047.jpg) ![Cluster auf Emulator 2](image/Ticket12_Tests/cluster_phone2.jpg)

![Meldungen auf Emulator 1](image/Ticket12_Tests/1797250346415.jpg) ![Meldungen auf Emulator 2](image/Ticket12_Tests/meldungen_phone2.jpg)

**Gemeinschaftliche Anzeige:** Emulator 2 zeigte zunächst die von Emulator 1 erstellten Meldungen, ohne selbst eine Meldung abzugeben. Anschließend wurde von Emulator 2 eine Meldung am ersten Standort erstellt und die Karte aktualisiert.

**Vergleich:** Nach dem Aktualisieren zeigte auch Emulator 1 den Cluster mit der Zahl 3. Beide Emulatoren zeigen beim Herauszoomen drei Meldungen als Cluster und beim Hineinzoomen zwei sichtbare Positionen. Zwei Meldungen liegen am selben Standort und überlagern sich.

**Ergebnis:** Bestanden.

### Neustart von App und Backend

**Durchführung:** Die App und das Backend wurden neu gestartet. Danach wurde die App bei laufendem Backend erneut geöffnet und die API erneut abgerufen.

**Beobachtung:** Die zuvor erstellte Meldung war weiterhin auf der Karte und in der API-Antwort sichtbar.

**Ergebnis:** Bestanden.

### Wiederholte Meldungen begrenzen

**Durchführung:** Auf Emulator 1 wurde am bereits gemeldeten Standort eine neue Meldung erstellt. Danach wurde eine weitere Meldung außerhalb des 30-Meter-Sperrradius gesendet. Anschließend meldete Emulator 2 am ersten Standort.

**Beobachtung:** Die Wiederholung am selben Standort wurde mit HTTP 409 abgelehnt; die API enthielt weiterhin nur die ursprüngliche Meldung. Die Meldung außerhalb des Radius und die Meldung von Emulator 2 wurden erfolgreich angenommen.

**Ergebnis:** Bestanden.

### Doppelte Übertragung

![API-Antwort mit vier Testmeldungen](image/Ticket12_Tests/DataBase2.jpg)

**Durchführung:** Eine Meldung wurde zweimal mit derselben Meldungs-ID und demselben Inhalt per API gesendet. Anschließend wurden die gespeicherten Meldungen nach dieser ID geprüft.

**Beobachtung:** Die erste Anfrage lieferte HTTP 201, die zweite HTTP 200. Die API enthielt genau einen Datensatz mit der verwendeten Meldungs-ID. Der Screenshot zeigt die API-Antwort nach den weiteren Tests mit insgesamt vier Meldungen; die per API doppelt gesendete Meldung ist einmal enthalten.

**Wiederholung des Tests:** Im Projektordner das Backend mit einer separaten Testdatenbank im temporären Ordner starten und dieses PowerShell-Fenster geöffnet lassen:

```powershell
$env:Database__Path = Join-Path $env:TEMP ("freepark-t12-{0}.db" -f (Get-Date -Format "yyyyMMdd-HHmmss"))
dotnet run --project .\backend\Freepark.Api.csproj --launch-profile http
```

In einem zweiten PowerShell-Fenster dieselbe Meldung zweimal senden und die Datensätze mit dieser Meldungs-ID zählen:

```powershell
$reportId = [guid]::NewGuid().ToString()
$installationId = [guid]::NewGuid().ToString()

$report = @{
    meldungId = $reportId
    installationId = $installationId
    breitengrad = 52.13050
    laengengrad = 11.64760
} | ConvertTo-Json

Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:5244/api/meldungen" -Method Post -ContentType "application/json" -Body $report | Select-Object StatusCode, Content
Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:5244/api/meldungen" -Method Post -ContentType "application/json" -Body $report | Select-Object StatusCode, Content

$reports = Invoke-RestMethod -Uri "http://localhost:5244/api/meldungen"
@($reports | Where-Object { $_.meldungId -eq $reportId }).Count
```

Erwartet werden HTTP 201 für die erste Anfrage, HTTP 200 für die zweite Anfrage und die Anzahl `1`. Die Befehle legen einen Testdatensatz in der verwendeten Datenbank an.

**Ergebnis:** Bestanden. Der Android-Wiederholungsversuch wurde in diesem Test nicht erneut durchgeführt; er ist in Ticket09 dokumentiert.
