**Reminder:** Create a separate branch for this ticket (for example, `Scaffolding_Ticket01`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your codechanges.

# Titel
Projektgrundgerüst für Android-App, Backend und SQLite einrichten

# Produktversion
**27a5a65**

# MPM-Netzplan-Assignment
- Vorbereitendes Ticket außerhalb der Vorgänge A–K; schafft die Grundlage für **B** (Backend/SQLite) und **C** (Android-App).

# Requirement
- **NFA-09:** Trennung von Oberfläche, Fachlogik und Datenzugriff sowie nachvollziehbare Einrichtung vorbereiten.
- **NFA-04:** Technische Grundlage für dauerhaft gespeicherte Daten schaffen. Die fachliche Speicherung von Meldungen folgt in späteren Tickets.

# Ausführungsumgebung
- Android-App mit Kotlin in Android Studio/Emulator.
- Backend mit C# und ASP.NET Core.
- SQLite-Datei, auf die ausschließlich das Backend zugreift.
- Konkrete SDK- und Emulatorversionen beim Umsetzen dokumentieren.

# Systemressourcen
- Lokaler Entwicklungsrechner und Android-Emulator; notwendige Mindestanforderungen beim Einrichten festhalten.

# Erwartetes Verhalten
- Das Repository enthält getrennte, startbare Grundprojekte für Android-App und Backend.
- Das Backend kann eine SQLite-Datenbankdatei an einem dauerhaft vorgesehenen Speicherort anlegen und nach einem Neustart erneut öffnen, ohne sie zu löschen.
- Das Android-Projekt lässt sich im Emulator starten; das Backend lässt sich lokal starten. Eine einfache technische Erreichbarkeitsprüfung der API ist möglich.
- Eine kurze Startanleitung erklärt Voraussetzungen, Startbefehle, Datenbankpfad und die lokale Verbindung vom Emulator zum Backend. Lokale Datenbankdateien und Geheimnisse werden nicht eingecheckt.
- Fachfunktionen wie Parkplatzmeldung, Kartenmarker und Hotspots sind **nicht** Teil dieses Tickets.

# Beobachtetes Verhalten
- Das Repository enthält derzeit Dokumentation und Diagramme, aber noch keine startbaren Grundprojekte für Android-App, Backend und SQLite.

# Zusammenfassung

Das startbare Grundgerüst aus Kotlin-/Compose-App, ASP.NET-Core-Backend und SQLite wurde eingerichtet. Backend-Build und Datenbank-Neustart, Android-Debug-Build und Emulatorstart sowie die Erreichbarkeit des Backends aus dem Emulator wurden erfolgreich geprüft; Startbefehle und Testergebnisse sind dokumentiert. Fachfunktionen folgen in späteren Tickets.
