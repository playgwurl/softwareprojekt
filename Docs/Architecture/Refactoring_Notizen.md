# Refactoring – Abgleich je Abbildung

Die MS3-Projektdoku zeigt pro Abbildung zuerst den Entwurf, dann den umgesetzten Stand und die Gründe für die Abweichungen. Als Vergleich dient der Stand der MS2-Abgabe in Commit `4793682`.

## Technische Infrastruktur

- **Planung.** Die Android-App sollte Meldungen per HTTPS an ein ASP.NET-Core-Backend senden und von dort abrufen. SQLite war für die Speicherung vorgesehen.
- **Ist-Stand.** Emulator und Backend laufen auf demselben Rechner. Das Backend greift dort auf die SQLite-Datei zu. Die App nutzt die Melde-API über HTTP. Den Kartenstil lädt sie separat per HTTPS von OpenFreeMap.
- **Abweichung und Grund.** Der Rechnerrahmen bildet den getesteten Betrieb ab. Die SQLite-Datei liegt beim Backend und wird beim Start initialisiert. OpenFreeMap ist als externer Dienst sichtbar. Die Verschlüsselung der Melde-API bleibt bei NFA-06 offen.

In der Projektdoku steht der Ist-Stand direkt nach „Geplante Technische Infrastruktur“.

## Frontend-Komponenten

- **Planung.** Die UI sollte den Ablauf an eine Meldungssteuerung abgeben, die Standortzugriff, Senden und Abruf koordiniert.
- **Ist-Stand.** `MapScreen` koordiniert Standortabfrage, Melden, erneutes Senden und Rückmeldung. `ReportController` ruft über `ParkingReportApi` Meldungen ab und hält den Ladezustand. Zwei Helfer speichern offene Meldungen und die Installationskennung. MapLibre zeigt die Meldepunkte und Hotspots.
- **Abweichung und Grund.** Senden und Abruf erscheinen als getrennte Wege, weil die App sie an unterschiedlichen Stellen steuert. Der Sendeablauf bleibt für MS3 in der getesteten Fassung. Lokale Daten und Kartendarstellung sind als eigene Bausteine sichtbar.

## Backend-Komponenten

- **Planung.** Der API-Eingang sollte Anfragen an eine Meldungslogik weitergeben. Diese sollte Prüfungen und Datenzugriff koordinieren.
- **Ist-Stand.** `Program.cs` nimmt Anfragen an, ruft die Eingabe- und Stadtgrenzenprüfung auf und bildet die HTTP-Antwort. Das Repository liest Meldungen, sucht bekannte IDs, prüft den Sperrradius und speichert. `ReportDistance` liefert den Abstand. `SqliteDatabase` stellt die Verbindungen bereit.
- **Abweichung und Grund.** Die Sammelrolle „Meldungslogik“ ist auf die tatsächlich beteiligten Bausteine verteilt. Radiusprüfung und Speicherung liegen in derselben SQLite-Transaktion, damit bei parallelen Meldungen die nächste Prüfung erst nach der laufenden Speicherung erfolgt.

## Frontend-Klassendiagramm

- **Planung (MS2).** Die Kartenansicht und die Meldungssteuerung waren als Klassen dargestellt. Die Kartenansicht sollte Meldungen und Rückmeldungen anzeigen. Die Meldungssteuerung sollte neue Meldungen, erneutes Senden und Abruf koordinieren. Standortzugriff und API-Client waren als eigene Klassen vorgesehen.
- **Ist-Stand.** `MapScreen` ist der Einstieg in die Kartenansicht und enthält den Sendeablauf. `ReportController` übernimmt den Meldungsabruf. Das Diagramm zeigt die tatsächlichen Methoden sowie die lokalen Speicherklassen, die ausgehende Meldung `ParkingReport`, die geladene Meldung `MapReport` und die MapLibre-Datenquelle.
- **Abweichung und Grund.** Der Entwurf bündelte Senden und Abruf in der Meldungssteuerung. Die Abbildung für MS3 zeigt die im Code getrennten Zuständigkeiten und die vorhandenen Datentypen. Ein Controller hält einen API-Client und null bis beliebig viele geladene Meldungen. Lokal kann höchstens eine offene Meldung gespeichert sein.

## Backend-Klassendiagramm

- **Planung (MS2).** `Meldungsverwaltung`, `Meldungsprüfung`, `Datenzugriff` und `Meldung` waren als Klassen dargestellt. Die Meldungsprüfung sollte Eingaben, Stadtgrenze und Wiederholungen prüfen. Der Datenzugriff sollte Meldungen lesen und speichern. Die Abstandsberechnung war als Methode von `Meldung` vorgesehen.
- **Ist-Stand.** Die Abbildung zeigt `Program.cs` als API-Einstieg. Eingabedaten, Validatoren, `MeldungRepository`, `ReportDistance` und `SqliteDatabase` erscheinen mit ihren tatsächlichen Methoden und Datentypen. `Meldung` hält die gespeicherten Daten.
- **Abweichung und Grund.** Die Aufgaben der Entwurfsklassen sind im Code auf den API-Einstieg, die Validatoren und das Repository verteilt. Das Repository nutzt `ReportDistance` für die Radiusprüfung. Es hält eine Referenz auf `SqliteDatabase`. Die null bis beliebig vielen Meldungen sind das Ergebnis eines Abrufs.
