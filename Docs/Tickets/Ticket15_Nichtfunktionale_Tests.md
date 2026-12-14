**Reminder:** Create a separate branch for this ticket (for example, `Qualitaet_Ticket15`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Nichtfunktionale Anforderungen prüfen und festgestellte Schwächen verbessern

# Produktversion

08bd285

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

- Die Ergebnisse der nichtfunktionalen Prüfungen sind in der Testübersicht zu Ticket 15 dokumentiert. NFA-01, NFA-03, NFA-04, NFA-05, NFA-07 und NFA-08 sind dort als erfüllt bewertet.
- Die Speicherung dauert laut manueller Prüfung etwa 3 Sekunden und überschreitet damit das vorläufige 2-Sekunden-Ziel. NFA-02 ist teilweise erfüllt.
- Bei der Stichwortsuche wurden keine Zugangsdaten oder privaten Schlüssel gefunden. Die API-Verbindung verwendet jedoch weiterhin unverschlüsseltes HTTP, daher ist NFA-06 teilweise erfüllt.
- Die Prüfung von NFA-09 sowie die Ergänzung konkreter Nachweise und der Testumgebung stehen noch aus. Festgestellte Abweichungen müssen durch Korrekturen oder eigene Folgetickets behandelt und nach einer Korrektur erneut geprüft werden.
