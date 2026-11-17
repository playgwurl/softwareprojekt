# Test-Workflow für Use Cases und Implementierungen

## **A – Testplanung:** Testziel und Testumgebung festlegen. Jeder USecase sieht mind. einen geeigneten Testfall vor.

   | Testebene | Kriterium | Überprüfung  |
   |---|---|---|
   | **Systemtest** | der Use Case ein sichtbares Verhalten aus Nutzersicht beschreibt | den vollständigen Ablauf in der App einschließlich Rückmeldung |
   | **Integrationstest** | das Ergebnis vom Zusammenspiel mehrerer Teile abhängt | Datenfluss und Schnittstellen zwischen App, API und SQLite |
   | **Komponententest** | eine einzelne Regel viele Grenz- oder Fehlerfälle hat | die Regel isoliert mit kontrollierten Eingaben und erwarteten Ausgaben |


   Pro Use Case eignet sich meist ein Sysemtest gut und wird meist Situationsabhängig durch einen Integrations- oder Komponententest ergänzt, sofern sie zweckgemäß sinnvolle Nachweise liefern können  
   Nicht Jeder Usecase benötigt zwangsweise alle Testebenen.


## **B – Testanalyse**

- Use Case und Requirements zuordnen.
- Erfolgsablauf und wichtige Fehlerfälle auswählen.
- Nach Risiko priorisieren: Datenverlust und falsche Speicherung zuerst.
- Pro Fall festhalten, **was** nachgewiesen werden muss.
- Testschritte und Testdaten erst in **C – Testdesign** definieren.

## **C – Testdesign**

Für jeden ausgewählten Case eine passende Technik wählen. Danach Vorbedingungen, Testdaten, Schritte und erwartetes Ergebnis festlegen und den geprüften Use Case beziehungsweise das Requirement zuordnen.

| Test | Definition (ausVL) | prüft |
|---|---|---|
| **Black-Box-Test** | Testfälle werden aus Anforderungen und Modellen ohne Kenntnis des Quellcodes abgeleitet | Ob das von außen beobachtbare Ergebnis zu Eingabe und Anforderung passt. |
| **Äquivalenzklassentest** | Eingaben mit voraussichtlich gleichem Verhalten werden zu Klassen zusammengefasst; aus jeder Klasse wird ein Vertreter getestet | Ob gültige und ungültige Eingabeklassen jeweils wie erwartet behandelt werden. |
| **Grenzwertanalyse** | Testwerte werden an den Rändern festgelegter Wertebereiche gewählt | Ob das Verhalten unmittelbar vor, auf und hinter einer Grenze korrekt wechselt. |
| **White-Box-Test** | Testfälle werden mit Kenntnis der internen Struktur oder des Quellcodes abgeleitet  | Ob wichtige Anweisungen und Entscheidungszweige tatsächlich durchlaufen werden |

Äquivalenzklassen und Grenzwerte sind konkrete Black-Box-Techniken.   
Auswahl der Tests sollen für die UseCases in den jeweiligen Use-Case-Tests begründet werden und sollen logisch sein. Falls ein Use Case es erfordert, können dort weitere Techniken ergänzt oder mehrere kombiniert werden.

### Kopiervorlage für einen Testfall

Diese Tabelle für jeden geplanten Testfall in die Use-Case-Tests kopieren. Die Felder bis zum erwarteten Ergebnis werden in **C** ausgefüllt; beobachtetes Ergebnis und Status erst nach der Durchführung in **D**.

| Feld | Eintrag |
|---|---|
| Testfall-ID und Titel | [eintragen] |
| Testebene | [Systemtest / Integrationstest / Komponententest] |
| Testtechnik und Begründung | [z. B. Black-Box-Test; warum passend?] |
| Verifizierter Use Case und Requirement | [UC-…; FA-… / NFA-…] |
| Vorbedingungen | [Ausgangszustand und benötigte Umgebung] |
| Testdaten | [konkrete Eingaben und Ausgangsdaten] |
| Testschritte | 1. [Aktion]<br>2. [Aktion]<br>3. [Prüfung] |
| Erwartetes Ergebnis / Nachbedingung | [konkret beobachtbarer Soll-Zustand] |
| Beobachtetes Ergebnis (**D**) | [nach Ausführung eintragen] |
| Status und Beleg (**D**) | [Bestanden / Fehlgeschlagen / Blockiert; Nachweis oder Fehlerticket] |

[Vorlesung 9 – Qualitätsmanagement](../SlidesSEITPM_forResearch/08_quality-deck.pdf). 


## **D – Testimplementierung und Durchführung**

- Testumgebung und Testdaten gemäß der Vorlage aus C vorbereiten.
- Testschritte ausführen; bei automatisierten Tests den Testcode starten.
- Beobachtetes Ergebnis, Testdatum und Produktversion festhalten.
- Mit dem erwarteten Ergebnis vergleichen: **bestanden**, **fehlgeschlagen** oder **blockiert**.
- Nachweis ergänzen, z. B. Testausgabe, API-Antwort oder Screenshot.
- Bei Fehlern ein Ticket mit reproduzierbaren Schritten erfassen; nach der Korrektur erneut testen.

## **E – Code Coverage (optional):** Abdeckung automatisierter Tests messen, falls möglich. Auffällige Lücken prüfen; keine fremden Beispielwerte übernehmen.
- Nutzen wir erstmal nicht.
