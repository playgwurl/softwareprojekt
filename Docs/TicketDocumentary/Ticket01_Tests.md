# Ticket01 – Tests des Projektgrundgerüsts

Reference to [Ticket01](../Tickets/Ticket01_Scaffolding.md).

| Prüfung | Erwartetes Ergebnis | Stand |
|---|---|---|
| Backend bauen | `dotnet build Freepark.sln` endet ohne Fehler. | Bestätigt: 0 Fehler, 0 Warnungen. |
| Backend lokal starten | `GET http://localhost:5244/` liefert `HTTP 200` und `Hello World!`. | Bestätigt, auch nach Neustart. |
| SQLite erneut öffnen | `Backend/data/freepark.db` bleibt nach einem Neustart vorhanden; der Backend-Start gelingt erneut. | Bestätigt. Noch keine fachlichen Tabellen oder Daten. |
| Android-Debug-Build | `:app:assembleDebug` erzeugt ein APK (Android Package). | Bestätigt: `BUILD SUCCESSFUL`. |
| Android-App starten | Die App öffnet sich im Emulator und zeigt `Hello Android!`. | durch Test auf Ticket-Branch bestätigt. |
| Emulator-Browser → Backend | `http://10.0.2.2:5244/` liefert `HTTP 200 OK` und `Hello World!`. | durch Test auf Ticket-Branch bestätigt. |

