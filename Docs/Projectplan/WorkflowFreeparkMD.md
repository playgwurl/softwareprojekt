# Arbeitsworkflow FreeparkMD

Wir arbeiten im Alltag **flussorientiert mit unserem Issue-Board**. Es zeigt die Tickets und ihren aktuellen Stand; ein zusätzliches Kanban-Werkzeug verwenden wir nicht. Der [MPM-Netzplan](MPM_Netzplan.drawio) gibt die groben Arbeitspakete A–K und ihre Abhängigkeiten vor. Die konkreten Arbeiten stehen als Tickets im Backlog. Änderungen am Umfang oder an der Reihenfolge stimmen wir im Team ab.

## Tickets und Board

- Für eine konkrete Aufgabe erstellen wir ein Issue nach dem [Ticket-Blueprint](ticketBlueprint.md). Es verweist auf den MPM-Vorgang und die betroffenen FA-/NFA-IDs aus dem [Anforderungskatalog](RequirementsEngineering_Entwurf.md). Ausgangsversion, Ist-Zustand und erwartetes Verhalten machen die Änderung nachvollziehbar.
- Alle Tickets bilden zusammen das **Product Backlog**. Wir halten dort auch bereits erledigte Arbeiten fest und ordnen die noch offenen Tickets nach Priorität. Für alte Arbeiten erfinden wir keine nachträglichen Sprints.
- Das Issue-Board zeigt mindestens **Offen → In Arbeit → Review/Test → Erledigt**. Zuständigkeit, Priorität und Sprint-Zuordnung pflegen wir als Board- oder Issue-Felder. Blockaden und neue Erkenntnisse halten wir am Ticket fest.
- Die Arbeit an einem Ticket erfolgt auf einem eigenen Branch. Nach Prüfung und Integration schließen wir das Ticket und setzen es auf „Erledigt“.

## Scrum-Rhythmus innerhalb des Workflows

- Wir planen Zeitabschnitte von **höchstens zwei Wochen**. Zu Beginn legen wir ein kurzes **Sprint-Ziel** fest und wählen die Tickets aus, die wir in diesem Zeitraum tatsächlich bearbeiten wollen. Diese Auswahl ist das **Sprint Backlog**; sie bleibt über die Sprint-Zuordnung im Issue-Board erkennbar.
- Während des Sprints stimmen wir uns regelmäßig zu Fortschritt, Blockaden und Änderungen ab. Neue oder geänderte Anforderungen werden als Tickets erfasst und im Product Backlog priorisiert. Wenn sich das Sprint Backlog ändern muss, halten wir die Entscheidung für das Team sichtbar fest.
- Am Ende zeigen und prüfen wir die Ergebnisse (**Review**). Anschließend besprechen wir kurz, was in der Zusammenarbeit funktioniert hat und was wir im nächsten Sprint verbessern (**Retrospektive**). Offene Tickets gehen sichtbar zurück ins Product Backlog oder werden neu eingeplant.
- Als erledigt gilt ein Ticket erst, wenn sein erwartetes Verhalten überprüft, relevante Tests durchgeführt und die Änderung integriert ist. Nichtfunktionale Anforderungen beachten wir bei der Umsetzung und prüfen sie zusätzlich bei Qualitätssicherung und Tests; sie werden nicht erst am Projektende begonnen.

## Backlogs für die Meilensteinabgabe

Das Issue-Board ist unsere laufende Arbeitsübersicht. Für die **formale Abgabe** übertragen wir den aktuellen Stand zusätzlich in das vorgegebene **Google-Sheets-Template**: alle Tickets einschließlich abgeschlossener Aufgaben ins Product Backlog, die Tickets des aktuellen Sprints in ein eigenes Sprint Backlog mit Ziel und Zeitraum. Wir prüfen die Übereinstimmung mit dem Issue-Board, exportieren beide aktuellen Ansichten als PDF und fügen sie dem Meilensteinbericht bei. Für Meilenstein 2 aktualisieren wir Product Backlog und Sprint Backlog(s) erneut.
