# Ticket01 – Aufbauprotokoll

Diese Doku hält fest, welche Schritte beim Aufbau des FreeparkMD-Scaffholding tatsächlich durchgeführt und geprüft wurden. Gelöst wird [Ticket01](../Tickets/Ticket01_Scaffolding.md).

Die einzelnen Prüffälle stehen in [Ticket01 – Tests](Ticket01_Tests.md).

Die Voraussetzungen und Startbefehle für weitere Teammitglieder stehen in der [Startanleitung](Ticket01_Startanleitung.md).

## Ausgangslage

- Das Repository enthält Anforderungen, Architekturdiagramme und Tickets.
- Die implementierung findet auf dem Branch `Ticket01_Scaffholding` statt.
- Ziel ist ein startbares Grundgerüst aus Kotlin-Android-App, C#-/ASP.NET-Core-Backend und einer dauerhaft gespeicherten SQLite-Datei.

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Lokale Werkzeuge geprüft | .NET SDK `8.0.419` ist installiert. Ein Android-SDK mit den Plattformen `android-35` und `android-36.1` ist vorhanden. |
| Versionen und Ressourcen festgehalten | Das Projekt nutzt Gradle Wrapper `9.3.1`, Android Gradle Plugin `9.1.1`, Kotlin `2.2.10` und eine Gradle-JVM mit Version `21`. Für Android Studio mit Emulator nennt die [Android-Dokumentation](https://developer.android.com/studio/install) mindestens 16 GB RAM; |
| Technischen Ablauf eingeordnet | Die Android-App spricht mit dem Backend; nur das Backend greift auf SQLite zu. |
| Projektordner angelegt | Im Repository liegen die Ordner `Android-App/` und `Backend/`. Das Protokoll liegt in `Docs/TicketDocumentary/`. |
| ASP.NET-Core-Grundprojekt korrigiert | Das Backend wurde vorerst falsch implementiert. Das Backend wurde unter `Backend/Backend/` erzeugt. --> Geändert zu `Backend/`  Alte generierte Build-Dateien wurden entfernt. |
| Solution und Git-Ausschlüsse ergänzt | `Freepark.sln` verweist auf `Backend/Freepark.Api.csproj`. `.gitignore` schließt generierte `bin/`- und `obj/`-Ordner aus. `dotnet build Freepark.sln` war ohne Warnungen oder Fehler erfolgreich. In unser Repository gelangen erstmal nun nur die Dateien die auch gezielt dort hin gehören. |
| Backend-Lauf geprüft | Das Backend wurde mit `dotnet run --project .\Backend\Freepark.Api.csproj --launch-profile http` gestartet und anschließend wieder gestoppt. |
| SQLite-Paket ergänzt | Das Backend-Projekt enthält `Microsoft.Data.Sqlite` in Version `8.0.33`. |
| Abhängigkeiten eingeordnet | Android Studio und .NET haben beim Anlegen der Grundprojekte Standardbibliotheken und Imports erzeugt. `Microsoft.Data.Sqlite` wurde zusätzlich für die technische Datenbankverbindung eingebunden. Fachliche Funktionen sind damit noch nicht umgesetzt. |
| SQLite-Startverbindung eingerichtet | `Program.cs` legt `Backend/data/` an und öffnet `Backend/data/freepark.db` beim Start. Die Datei wird durch `.gitignore` vom Git-Tracking ausgeschlossen. Fachliche Tabellen wurden noch nicht angelegt. |
| Laufzeit und Neustart geprüft | `dotnet build Freepark.sln` war ohne Fehler oder Warnungen erfolgreich. Der Prüf-Endpunkt antwortete vor und nach einem Neustart mit `HTTP 200: Hello World!`; die SQLite-Datei war nach beiden Starts vorhanden. |
| Android-Grundprojekt gebaut und gestartet | Das Kotlin-/Compose-Projekt liegt unter `Android-App/`. Wegen des nicht-ASCII-Zeichens im übergeordneten Windows-Pfad wurde `android.overridePathCheck=true` in `gradle.properties` gesetzt (Der Fehler stammt aus Jakobs Dateipfad --> kompilierte nicht wegen "Fünftes Semester"). `:app:assembleDebug` endete mit `BUILD SUCCESSFUL`; `app/build/outputs/apk/debug/app-debug.apk` wurde erzeugt. Der Emmulator zeigt: `Hello Android!`. |
| Emulator-zu-Backend-Verbindung geprüft | Auf dem Test-Mac von Sarina lief das Backend auf Port `5244`. Der Browser im Android-Emulator rief `http://10.0.2.2:5244/` auf und erhielt `HTTP 200 OK` mit `Hello World!`. |
| Startanleitung ergänzt | `Ticket01_Startanleitung.md` beschreibt Voraussetzungen, Backend- und Android-Start, SQLite-Dateipfad, Git-Ausschlüsse und den lokalen Emulator-zu-Backend-Test. Das Root-README verlinkt die Anleitung. |

## Ergbnis
Backend-Build: erfolgreich, 0 Warnungen und 0 Fehler. HTTP-Prüfung: `200`, Inhalt `Hello World!`. SQLite-Datei: vorhanden, durch Git ignoriert und bei einem zweiten Backend-Start erneut geöffnet. Da noch keine Tabellen angelegt wurden, enthält die Datei bisher keine fachlichen Daten. Android-Debug-Build: erfolgreich, APK (Android Package) vorhanden. Android-Lauf: Test bestätigt `Hello Android!` im Emulator. Emulator-Browser auf dem Test-Mac: `HTTP 200 OK` von `http://10.0.2.2:5244/`.
