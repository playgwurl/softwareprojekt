**Reminder:** Create a separate branch for this ticket (for example, `Funktionstests_Ticket14`) and open one merge request so changes remain traceable. Make any necessary adjustments as you work and document them in the ticket. Also use comments in your code changes.

# Titel

Funktionale Anforderungen und Use Cases systematisch testen

# Produktversion

[e255dc8](https://github.com/playgwurl/softwareprojekt/commit/e255dc83405f728ca39799436f2bf203b47ae790)

# MPM-Netzplan-Assignment

- **J:** Bedienung, Fehlerbehandlung und Qualitätsziele prüfen.

# Requirement

- **FA-01 bis FA-11:** Erfüllung der funktionalen Anforderungen prüfen.
- **NFA-09:** Testfälle und Ergebnisse für das Team nachvollziehbar dokumentieren.

# Ausführungsumgebung

- Integrierte Android-App, ASP.NET-Core-API und SQLite aus Ticket12; bestehende Use-Case-Beschreibungen.

# Systemressourcen

- Emulator oder Testgerät, lokales Backend und definierte Testdaten.

# Erwartetes Verhalten

- Für jeden dokumentierten Use Case wird mindestens ein Testfall nach dem festgelegten Testworkflow aus unserer Projektdokumentation durchgeführt. Relevante Alternativ-, Fehler- und Grenzfälle werden berücksichtigt.
- Die funktionalen Anforderungen FA-01 bis FA-11 werden den zugehörigen Testfällen zugeordnet und auf ihre Erfüllung geprüft.
- Vorhandene Testergebnisse aus früheren Tickets werden übernommen, sofern Testbedingungen und Produktversion nachvollziehbar und für den geprüften Stand weiterhin gültig sind. Fehlende Nachweise werden durch zusätzliche Tests ergänzt.
- Jeder Testfall enthält Vorbedingungen, Testdaten, Durchführung, erwartetes Ergebnis, tatsächliches Ergebnis und Status.
- Ergebnisse werden durch geeignete Belege wie Screenshots, API-Antworten oder Testprotokolle nachvollziehbar gemacht.
- Abweichungen und nicht erfüllte Anforderungen werden ausdrücklich dokumentiert. Nach einer Fehlerkorrektur werden die betroffenen Tests erneut durchgeführt.

# Ziel

- Entstehung einer übersichtlich strukturierte Word-Datei, deren Inhalte direkt in die Qualitätssicherung unserer finalen Projektdokumentation übernommen werden können.
- Die Datei enthält die durchgeführten Use-Case-Tests sowie eine Übersicht der funktionalen Anforderungen mit Erfüllungsstatus und zugehörigem Nachweis.
- Es soll ein Erfüllungsstatus vorgewiesen werden und falls Einschränkungen vorliegen gehören sie kurz begründet. Auch vorzufinden in `Projektdokumentation3.1_FreeparkMD`

# Beobachtetes Verhalten

- Die Use Cases wurden laut Testdurchführung geprüft und mit Screenshots dokumentiert.
- Die Testübersicht bewertet alle funktionalen Anforderungen als erfüllt.

# Zusammenfassung

- Die durchgeführten Use-Case-Tests und ergänzenden Prüfungen sind den funktionalen Anforderungen FA-01 bis FA-11 zugeordnet.
- Die App bestätigt erfolgreich gespeicherte Meldungen und gibt bei Berechtigungs-, Standort- und Übertragungsfehlern eine Rückmeldung. Beim Meldungsabruf werden Ladezustand und Fehler angezeigt; ein erneuter Abruf ist über „Erneut versuchen“ möglich.
- Im aktuellen Code ist während des Sendens jedoch noch kein sichtbarer Übertragungsstatus vorgesehen. Fachliche Ablehnungen werden bisher nur mit HTTP-Status statt einer erklärenden Meldung angezeigt.
- Für den Abschluss sind die konkreten Belegverweise und die Testumgebung vollständig festzuhalten sowie die Ergebnisse in die vorgesehene Word-Datei beziehungsweise Projektdokumentation zu übernehmen.
