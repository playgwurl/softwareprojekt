# Testfälle zu den fünf Use Cases

Grundlage: [Use Cases](UseCases.md), [Test-Workflow (+ Vorlage)](WorkflowForTestsFreeparkMD.md) und [Anforderungskatalog](../RequirementsEngineering_Entwurf.md).  
Dies sind **geplante Testfälle**. Beobachtete und belegte Ergebnisse  werden erst bei der Durchführung nach Implementierung eingetragen; derzeit ist keiner dieser vollständigen Use-Case-Tests ausgeführt.

Für alle Tests gilt: isolierte Testdatenbank, dokumentierter Commit und dokumentierte Android-/Backend-Testumgebung. `P0 = 52.1205, 11.6276` ist ein Beispielpunkt in Magdeburg.   
`I-A` und `I-B` bezeichnen zwei getrennte App-Installationen.  
Für TC-UC3 gilt zusätzlich: `R` ist der für den Test beim Backend-Start konfigurierte Sperrradius; aktueller Erprobungswert: 30 m. Den verwendeten Wert im Testprotokoll festhalten.
`Pnah` liegt weniger  als `R` von `P0` entfernt,  
`Pfern` mehr als `R` von allen bisherigen Punkten derselben Installation.  
 `M1`, `M2` und `M3` sind drei unterschiedliche Meldungs-IDs und nur der Retry von `M1` verwendet dieselbe ID erneut.  
 *TC-UC3 verwendet den Sperrradius in Metern; TC-UC4 verwendet die getrennte Clusterregel (derzeit 50 Bildschirmpixel, Cluster-Zoomstufe maximal 14).*


## TC-UC1 – Gemeinschaftliche Meldungen ansehen

| Feld | Eintrag |
|---|---|
| **Testfall-ID und Titel** | TC-UC1 – Meldung einer anderen Installation laden |
| **Testebene** | Systemtest |
| **Testtechnik und Begründung** | Black-Box-Test: Entscheidend ist, was ohne eigene Meldung und ohne Standortfreigabe auf der Karte erscheint. |
| **Verifizierter Use Case und Requirement** | UC-1; FA-01, FA-02 |
| **Vorbedingungen** | Backend und App laufen; die Testdatenbank ist vorbereitet. `I-B` hat selbst nichts gemeldet und der App keine Standortberechtigung erteilt. |
| **Testdaten** | Eine gespeicherte Meldung von `I-A` an `P0`; ansonsten leere Testdatenbank. |
| **Testschritte** | 1. Testmeldung von `I-A` in der Testdatenbank bereitstellen.<br>2. App als `I-B` öffnen.<br>3. Kartenansicht laden beziehungsweise aktualisieren.<br>4. Position `P0` auf der Karte prüfen. |
| **Erwartetes Ergebnis / Nachbedingung** | Karte ist bedienbar; die Meldung von `I-A` ist bei `P0` sichtbar, obwohl `I-B` weder selbst gemeldet noch Standortzugriff gewährt hat. |
| **Beobachtetes Ergebnis (D)** | Noch nicht ausgeführt. |
| **Status und Beleg (D)** | **Blockiert** – Abruf-API und Kartenmarker aus Ticket06/08 fehlen noch; Beleg nach Durchführung ergänzen. |

## TC-UC2 – Parkmöglichkeit melden

| Feld | Eintrag |
|---|---|
| **Testfall-ID und Titel** | TC-UC2 – Gültige Meldung speichern und gemeinschaftlich anzeigen |
| **Testebene** | Systemtest |
| **Testtechnik und Begründung** | Black-Box-Test: Der vollständige Meldeablauf wird anhand der sichtbaren Rückmeldung und des späteren Abrufs geprüft. |
| **Verifizierter Use Case und Requirement** | UC-2; FA-03 bis FA-07, FA-10; NFA-04 |
| **Vorbedingungen** | Backend und App laufen; isolierte Testdatenbank. `I-A` hat Standortberechtigung; für `I-B` steht eine zweite Installation bereit. |
| **Testdaten** | Simulierter aktueller Standort `P0` innerhalb Magdeburgs; neue Meldungs-ID von `I-A`. |
| **Testschritte** | 1. Standort des Emulators auf `P0` setzen.<br>2. In `I-A` den Meldebutton betätigen.<br>3. Rückmeldung abwarten.<br>4. Gespeicherte Position und Zeitstempel über API beziehungsweise Testdatenbank prüfen.<br>5. Karte in `I-B` laden. |
| **Erwartetes Ergebnis / Nachbedingung** | Erst nach erfolgreicher Speicherung erscheint eine Erfolgsbestätigung. Genau eine Meldung mit `P0` und serverseitigem Zeitstempel ist vorhanden und für `I-B` sichtbar. |
| **Beobachtetes Ergebnis (D)** | Noch nicht ausgeführt. |
| **Status und Beleg (D)** | **Blockiert** – Melde- und Abrufablauf aus Ticket05–08/12 fehlen noch; Beleg nach Durchführung ergänzen. |

## TC-UC3 – Erneute Meldung behandeln

| Feld | Eintrag |
|---|---|
| **Testfall-ID und Titel** | TC-UC3 – Identischen Retry und neue Punkte unterscheiden |
| **Testebene** | Integrationstest (API und SQLite) |
| **Testtechnik und Begründung** | Black-Box-Test mit Äquivalenzklassen und Grenzwerten: identische ID, neue ID innerhalb des Sperrradius und neue ID außerhalb werden getrennt geprüft. |
| **Verifizierter Use Case und Requirement** | UC-3; FA-08, FA-11 |
| **Vorbedingungen** | Melde-API und isolierte Testdatenbank laufen. Der Sperrradius `R` ist festgelegt und die Testpunkte sind mit überprüften Abständen gewählt. |
| **Testdaten** | Installation `I-A`; Ausgangspunkt `P0`; Meldung `M1`; neuer Punkt `Pnah` mit Abstand `< R` zu `P0`; neuer Punkt `Pfern` mit Abstand `> R` zu allen Punkten von `I-A`. Für neue Vorgänge werden neue IDs `M2` und `M3` verwendet. |
| **Testschritte** | 1. `M1` von `I-A` bei `P0` speichern.<br>2. Identischen Request `M1` unverändert erneut senden.<br>3. `M2` von `I-A` bei `Pnah` senden.<br>4. `M3` von `I-A` bei `Pfern` senden.<br>5. API-Antworten und Datensätze prüfen. |
| **Erwartetes Ergebnis / Nachbedingung** | Der identische Retry wird als bereits gespeichert bestätigt und erzeugt keinen zweiten Datensatz. `M2` wird wegen des Radius abgelehnt; `M3` wird gespeichert. Insgesamt liegen genau zwei Meldungen vor. |
| **Beobachtetes Ergebnis (D)** | Noch nicht ausgeführt. |
| **Status und Beleg (D)** | **Blockiert** – API-Idempotenz und Radiusregel aus Ticket05/09/10 fehlen noch; `R` und konkrete Punkte vor Ausführung eintragen. |

## TC-UC4 – Hotspots ansehen

| Feld | Eintrag |
|---|---|
| **Testfall-ID und Titel** | TC-UC4 – Nahe Meldungen und Einzelmeldung darstellen |
| **Testebene** | Systemtest |
| **Testtechnik und Begründung** | Black-Box-Test mit Äquivalenzklassen: eine räumliche Gruppe und ein einzelner entfernter Punkt müssen unterschiedlich erscheinen. |
| **Verifizierter Use Case und Requirement** | UC-4; FA-02, FA-09; NFA-07 |
| **Vorbedingungen** | Meldungsabruf und Hotspot-Darstellung laufen. Die dokumentierte Gruppierungsregel steht fest; die Karte kann die Testmeldungen laden. |
| **Testdaten** | Mindestens zwei Meldungen verschiedener Installationen innerhalb der festgelegten Hotspot-Gruppierung und eine deutlich entfernte Meldung außerhalb der Gruppe; genaue Koordinaten vor Ausführung dokumentieren. |
| **Testschritte** | 1. Testmeldungen bereitstellen.<br>2. Karte öffnen oder aktualisieren.<br>3. Gruppe und entfernten Punkt ansehen.<br>4. Prüfen, ob die Meldungen der Gruppe einzeln nachvollziehbar bleiben. |
| **Erwartetes Ergebnis / Nachbedingung** | Die nahen Meldungen erscheinen als Hotspot mit erkennbarer Anzahl oder Stärke. Der entfernte Punkt bleibt einzeln sichtbar; die zugrunde liegenden Meldungen bleiben nachvollziehbar. Die Anzeige behauptet keine freien Stellplätze. |
| **Beobachtetes Ergebnis (D)** | Noch nicht ausgeführt. |
| **Status und Beleg (D)** | **Blockiert** – Kartenmarker und Hotspot-Darstellung aus Ticket08/11 fehlen noch; Testkoordinaten nach Festlegung der Regel ergänzen. |

## TC-UC5 – Rückmeldung zum Meldevorgang erhalten

| Feld | Eintrag |
|---|---|
| **Testfall-ID und Titel** | TC-UC5 – Erfolg und unklare Übertragung behandeln |
| **Testebene** | Systemtest |
| **Testtechnik und Begründung** | Black-Box-Test: Sichtbare Statusmeldungen und ein erneuter Versuch nach Verbindungsabbruch werden aus Nutzersicht geprüft. |
| **Verifizierter Use Case und Requirement** | UC-5; FA-08, FA-10; NFA-03, NFA-04 |
| **Vorbedingungen** | App, API und SQLite laufen; Standortfreigabe ist erteilt. Ein Verbindungsabbruch nach Absenden, aber vor Empfang der Bestätigung ist reproduzierbar simulierbar. |
| **Testdaten** | Zwei neue, zulässige Meldevorgänge derselben Installation an ausreichend weit entfernten Punkten; für den zweiten Vorgang bleibt die generierte Meldungs-ID beim Retry unverändert. |
| **Testschritte** | 1. Ersten Meldevorgang auslösen; Übertragungs- und Erfolgsanzeige prüfen.<br>2. Zweiten Meldevorgang auslösen und die Verbindung vor der Bestätigung unterbrechen.<br>3. Fehlerrückmeldung und Bedienbarkeit prüfen.<br>4. Verbindung herstellen und denselben zweiten Vorgang erneut senden.<br>5. ID, Inhalt und Anzahl gespeicherter Datensätze prüfen. |
| **Erwartetes Ergebnis / Nachbedingung** | Die App zeigt den laufenden und den erfolgreichen Zustand. Beim Abbruch zeigt sie keinen unbestätigten Erfolg, sondern einen verständlichen Fehler und bleibt bedienbar. Der Retry verwendet denselben Request; unabhängig davon, ob dessen erster Versand bereits gespeichert wurde, entsteht höchstens ein Datensatz für die zweite Meldungs-ID. |
| **Beobachtetes Ergebnis (D)** | Noch nicht ausgeführt. |
| **Status und Beleg (D)** | **Blockiert** – Meldeablauf, Retry und Fehler-UI aus Ticket05/07/09/13 fehlen noch; Beleg nach Durchführung ergänzen. |


--- 
## UseCase Test Sarina - Min (Introduction use)
### UC-1 – Gemeinschaftliche Meldungen ansehen
Wir hinterlegen eine Testmeldung mit bekannten Koordinaten im Backend. Anschließend öffnen wir die Karte in einer App-Installation ohne Standortberechtigung und ohne eigene Meldungen. Wir prüfen, ob die Testmeldung an der hinterlegten Position angezeigt wird.

### UC-2 – Parkmöglichkeit melden
Wir erteilen der App die Standortberechtigung und melden eine Parkmöglichkeit an einem Teststandort innerhalb Magdeburgs. Wir prüfen, ob die App den Erfolg bestätigt, das Backend die Meldung mit Position und Zeitstempel speichert und die Meldung in einer zweiten App-Installation auf der Karte erscheint.

### UC-3 – Erneute Meldung behandeln
Wir senden eine bereits gespeicherte Meldung mit derselben Meldungs-ID erneut und prüfen, ob es bei einem Datensatz bleibt. Danach starten wir mit derselben App-Installation zwei neue Meldevorgänge. Die Meldung innerhalb des festgelegten Radius soll abgelehnt werden, die Meldung außerhalb des Radius soll gespeichert werden.

### UC-4 – Hotspots ansehen
Wir laden mehrere nahe beieinanderliegende Testmeldungen und eine weiter entfernte Meldung. Wir prüfen, ob die nahen Meldungen als Hotspot dargestellt werden, ob die Häufung erkennbar ist und ob die einzelnen Meldungen weiterhin nachvollziehbar sind. Die entfernte Meldung soll als Einzelpunkt sichtbar bleiben.

### UC-5 – Rückmeldung zum Meldevorgang erhalten
Wir lösen eine Meldung aus und prüfen, ob die App die laufende Übertragung und anschließend die erfolgreiche Speicherung anzeigt. In einem zweiten Durchlauf unterbrechen wir die Verbindung, bevor die Bestätigung bei der App ankommt. Wir prüfen, ob die App den Übertragungsfehler verständlich anzeigt und einen erneuten Versuch mit derselben Meldungs-ID und demselben Inhalt ermöglicht.


