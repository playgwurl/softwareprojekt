**Reminder:** Create a separate branch for this ticket (for example, `Qualitaet_Ticket15`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel
Nichtfunktionale Anforderungen prüfen und festgestellte Schwächen verbessern

# Produktversion

# MPM-Netzplan-Assignment
- **J:** Bedienung, Fehlerbehandlung und Qualitätsziele prüfen.

# Requirement
- **NFA-01 bis NFA-09:** Bedienbarkeit, Reaktionszeit, Robustheit, Persistenz, Datensparsamkeit, Sicherheit, Darstellung, Android-Kompatibilität und Wartbarkeit prüfen.

# Ausführungsumgebung
- Integrierte Android-App, ASP.NET-Core-API und SQLite; vereinbarte Android-Versionen und Testgeräte.

# Systemressourcen
- Emulator oder Testgerät, lokal gestartetes Backend und stabile Testverbindung für Zeitmessungen.

# Erwartetes Verhalten
- Für jede NFA ist ein prüfbarer Nachweis mit Testumgebung und Ergebnis dokumentiert; noch offene Zielwerte oder Testgeräte werden vor dem Test festgelegt.
- Abruf und Speicherung werden bei stabiler Verbindung gegen das vorläufige 2-Sekunden-Ziel geprüft, ohne die App-Oberfläche zu blockieren.
- Neustart, Offlinefall und verweigerte Berechtigung werden getestet; außerdem werden fehlende Hintergrundortung, verschlüsselte API-Kommunikation und das Fehlen von Geheimnissen im Repository geprüft.
- Abweichungen führen zu nachvollziehbaren Korrekturen oder eigenen Tickets; die betroffenen Tests werden anschließend wiederholt.

# Beobachtetes Verhalten
- Vor Testbeginn vorhandene Qualitätsnachweise und bekannte Probleme anhand der eingetragenen Produktversion prüfen und hier festhalten.

# Zusammenfassung

