# Ticket01 – Grundgerüst starten

Benötigt: .NET SDK 8 und Android Studio mit Android SDK und Emulator.

## Backend

Im Repository-Hauptordner:

```text
dotnet run --project Backend/Freepark.Api.csproj --launch-profile http
```

`http://localhost:5244/` zeigt `Hello World!`. Die SQLite-Datei liegt unter `Backend/data/freepark.db` und wird beim ersten Start angelegt.

## Android-App

`Android-App/` in Android Studio öffnen, Emulator auswählen und das Modul `app` mit **Run** starten. Erwartet: `Hello Android!`.

Nur eine Debug-APK bauen, ohne den Emulator zu starten (im Ordner `Android-App/`):

```text
Windows: .\gradlew.bat :app:assembleDebug
macOS:   ./gradlew :app:assembleDebug
```

## Verbindung prüfen

Backend und Emulator auf demselben Rechner starten. Im **Emulator-Browser** `http://10.0.2.2:5244/` öffnen; erwartet wird bisher nur `Hello World!`.
