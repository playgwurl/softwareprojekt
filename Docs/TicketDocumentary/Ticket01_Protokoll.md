# Ticket01 – Aufbauprotokoll

Dieses Dokument hält fest, welche Schritte beim Aufbau des Projektgrundgerüsts tatsächlich durchgeführt und geprüft wurden. Grundlage ist [Ticket01](../Tickets/Ticket01_Scaffolding.md). Offene Schritte sind ausdrücklich als offen markiert.

## Ausgangslage

- Das Repository enthält Anforderungen, Architekturdiagramme und Tickets. Das minimale Backend-Projekt wurde inzwischen angelegt; ein Android-Projekt besteht noch nicht.
- Die Arbeit findet auf dem bereits vorhandenen Branch `Ticket01_Scaffholding` statt.
- Ziel ist ein startbares Grundgerüst aus Kotlin-Android-App, C#-/ASP.NET-Core-Backend und einer dauerhaft gespeicherten SQLite-Datei. Parkplatzmeldungen, Karte und Hotspots gehören nicht zu Ticket01.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Ticket01 und Repository-Stand geprüft | Umfang und Ausgangslage bestätigt; noch keine Anwendungsprojekte vorhanden. |
| Lokale Werkzeuge geprüft | .NET SDK `8.0.419` ist installiert. Ein Android-SDK mit den Plattformen `android-35` und `android-36.1` ist vorhanden. |
| Technischen Ablauf eingeordnet | Die Android-App spricht mit dem Backend; nur das Backend greift auf SQLite zu. |
| Aufbauprotokoll angelegt | Künftige Einrichtungsschritte und Prüfergebnisse werden hier ergänzt. |
| Projektordner angelegt und geprüft | Im Repository liegen die noch leeren Ordner `Android-App/` und `Backend/`. Das Protokoll liegt unter `Docs/TicketDocumentary/`. |
| ASP.NET-Core-Grundprojekt korrigiert | Das zunächst unter `Backend/Backend/` erzeugte Projekt wurde nach `Backend/` verschoben. Alte generierte Build-Dateien wurden entfernt. `dotnet build Backend/Freepark.Api.csproj` war anschließend ohne Warnungen oder Fehler erfolgreich. |
| Solution und Git-Ausschlüsse ergänzt | `Freepark.sln` verweist auf `Backend/Freepark.Api.csproj`. `.gitignore` schließt generierte `bin/`- und `obj/`-Ordner aus. `dotnet build Freepark.sln` war ohne Warnungen oder Fehler erfolgreich. |
| Backend-Lauf geprüft | Das Backend wurde mit `dotnet run --project .\Backend\Freepark.Api.csproj --launch-profile http` gestartet und anschließend wieder gestoppt. |
| SQLite-Paket ergänzt | Das Backend-Projekt enthält `Microsoft.Data.Sqlite` in Version `8.0.33`. |
| SQLite-Startverbindung eingerichtet | `Program.cs` legt `Backend/data/` an und öffnet `Backend/data/freepark.db` beim Start. Die Datei wird durch `.gitignore` vom Git-Tracking ausgeschlossen. Fachliche Tabellen wurden noch nicht angelegt. |
| Laufzeit und Neustart geprüft | `dotnet build Freepark.sln` war ohne Fehler oder Warnungen erfolgreich. Der Prüf-Endpunkt antwortete vor und nach einem Neustart mit `HTTP 200: Hello World!`; die SQLite-Datei war nach beiden Starts vorhanden. |
| Android-Grundprojekt gebaut | Das Kotlin-/Compose-Projekt liegt unter `Android-App/`. Wegen des nicht-ASCII-Zeichens im übergeordneten Windows-Pfad wurde `android.overridePathCheck=true` in `gradle.properties` gesetzt. `:app:assembleDebug` endete mit `BUILD SUCCESSFUL`; `app/build/outputs/apk/debug/app-debug.apk` wurde erzeugt. Ein Emulatorstart wurde noch nicht geprüft. |

## Nächste Schritte – noch offen

1. Konkrete Android-/Backend-Werkzeugversionen und die Projektdateien innerhalb der vorhandenen Ordner festlegen.
2. Das gebaute Kotlin-Android-Projekt im Emulator starten.
3. Verbindung vom Emulator zum Backend prüfen.
4. Startbefehle, Datenbankpfad, lokale Konfiguration und erforderliche Ressourcen dokumentieren; lokale Datenbankdateien und Geheimnisse vom Git-Tracking ausschließen.

## Prüfergebnisse

Backend-Build: erfolgreich, 0 Warnungen und 0 Fehler. HTTP-Prüfung: `200`, Inhalt `Hello World!`. SQLite-Datei: vorhanden, durch Git ignoriert und bei einem zweiten Backend-Start erneut geöffnet. Da noch keine Tabellen angelegt wurden, enthält die Datei bisher keine fachlichen Daten. Android-Debug-Build: erfolgreich, APK vorhanden; Lauf im Emulator noch offen.
