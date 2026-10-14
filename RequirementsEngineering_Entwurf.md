# Funktionale und nichtfunktionale Anforderungen

**Projekt:** Android-App für kostenlose Parkmöglichkeiten in Magdeburg  
**Status:** Vorschläge zur Abstimmung. **Kern** = für die erste Version empfohlen; **Optional** = mögliche Erweiterung.

## Funktionale Anforderungen (FA)

Was soll die Anwendung können?

| ID | Anforderung | Beschreibung | Umfang |
|---|---|---|---|
| FA-01 | Karte anzeigen | Die App zeigt eine Karte von Magdeburg, die Nutzer verschieben und zoomen können. | ? |
| FA-02 | Gemeinschaftliche Meldungen anzeigen | Die App ruft die gemeinschaftlich gesammelten Parkplatzmeldungen aller Nutzer vom Backend ab und stellt sie an ihrer Position auf der Karte dar. Nutzer können diese auch ansehen, ohne selbst eine Meldung abgegeben zu haben. | Kern |
| FA-03 | Standortberechtigung behandeln | Die App fragt vor der Standorterfassung nach der Berechtigung. Bei Ablehnung bleibt die Kartenansicht nutzbar. | ? |
| FA-04 | Standort erfassen | Bei einer aktiv ausgelösten Meldung erfasst die App einmalig den aktuellen Standort. Ist kein geeigneter Standort verfügbar, wird keine Meldung übermittelt. | Kern |
| FA-05 | Parkmöglichkeit melden | Nutzer können über einen Button eine kostenlose Parkmöglichkeit am erfassten Standort an das Backend melden. | Kern |
| FA-06 | Meldungen prüfen | Das Backend prüft Meldungen auf vollständige Daten und gültige Koordinaten. Ungültige Meldungen werden abgelehnt. | Kern |
| FA-07 | Meldungen speichern | Das Backend speichert gültige Meldungen mit Position und Zeitstempel zentral und stellt sie allen Nutzern zum Abruf bereit. | Kern |
| FA-08 | Doppelte Übertragungen erkennen | Die App erzeugt für jeden neuen Meldevorgang eine eindeutige technische Meldungs-ID und übermittelt sie zusammen mit der Position. Bei erneuten Übertragungsversuchen desselben Vorgangs bleiben ID und Meldungsinhalt unverändert. Das Backend speichert pro Meldungs-ID höchstens einen Datensatz. Ob ein neuer Meldevorgang zulässig ist, richtet sich zusätzlich nach FA-11. | Kern |
| FA-09 | Hotspots darstellen | Räumlich nahe Meldungen werden zusammengefasst. Ihre Anzahl wird durch eine Zahl oder die Stärke der Darstellung erkennbar. | Kern |
| FA-10 | Rückmeldung geben | Die App zeigt an, ob eine Meldung übertragen wird, erfolgreich gespeichert wurde oder ein Fehler aufgetreten ist. Bei Fehlern kann der Nutzer erneut versuchen. | Kern |
| FA-11 | Wiederholte Meldungen begrenzen | Nutzer können mehrere sinnvolle Parkmöglichkeiten melden. Wiederholtes Betätigen des Meldebuttons und geringfügige Standortänderungen dürfen nicht zu beliebig vielen zusätzlichen Meldungen führen. Die Regeln für Abstand, gegebenenfalls Zeit und Wiedererkennung werden später festgelegt; Benutzerprofile werden damit nicht vorausgesetzt. | Kern |

## Nichtfunktionale Anforderungen (NFA)

Welche Qualität soll die Anwendung erfüllen?

| ID | Anforderung | Beschreibung | Umfang |
|---|---|---|---|
| NFA-01 | Einfache Bedienung | Kartenansicht und Meldebutton sind direkt auf der Hauptansicht erreichbar.| Kern |
| NFA-02 | Reaktionsgeschwindigkeit | Die Oberfläche bleibt während Netzwerkzugriffen bedienbar. Als vorläufiges Ziel sollen Abruf und Speicherung bei stabiler Verbindung jeweils innerhalb von 2 Sekunden beantwortet werden. | Kern |
| NFA-03 | Robustheit | Fehlende Internetverbindung, verweigerte Berechtigungen und Serverfehler führen nicht zum Absturz. Nach Behebung ist die Nutzung ohne Neustart möglich. | ? |
| NFA-04 | Datenbeständigkeit | Erfolgreich gespeicherte Meldungen bleiben nach einem Neustart von App und Backend erhalten. Eine Speicherung wird erst nach ihrem erfolgreichen Abschluss bestätigt. | Kern |
| NFA-05 | Datensparsamkeit | Die App erfasst den Standort nur für aktiv ausgelöste Meldungen. Sie erstellt keine Bewegungsprofile und führt keine Hintergrundortung durch. | Kern |
| NFA-06 | Sicherheit | Die Kommunikation mit dem Backend erfolgt verschlüsselt. Datenbankzugänge und private Schlüssel werden nicht im App-Code oder Repository hinterlegt. | ? |
| NFA-07 | Verständliche Darstellung | Hotspots sind als Häufung von Nutzermeldungen erkennbar. Die Darstellung behauptet weder aktuell freie Stellplätze noch eine geprüfte Parkberechtigung. | Kern |
| NFA-08 | Android-Kompatibilität | Kartenansicht, Standorterfassung und Meldevorgang funktionieren auf den gemeinsam festgelegten Android-Versionen und Testgeräten. | ? |
| NFA-09 | Wartbarkeit und Nachvollziehbarkeit | Oberfläche, Fachlogik und Datenzugriff sind getrennt strukturiert. Einrichtung, Schnittstellen und zentrale Entscheidungen sind so dokumentiert, dass andere Teammitglieder das System starten und erklären können. | Kern |

*Noch zu konkretisieren: Bedeutung von „kostenlos“, benötigte Standortgenauigkeit, Regel zur Hotspot-Bildung sowie Testbedingungen für Antwortzeiten und Android-Kompatibilität.*
Kostenlos: Parkplätze, die der Nutzer als kostenfrei empfindet. Ähnlich wie bei der Blitzer app geht der Mensch davon aus, aus Erfahrung, Vorwissen oder Infos dort befände sich ein Blitzer. Nach gleichem Ansatz verfolgen wir die Nutzung von Parkplätzen. Der Nutzer weiß hier kann ich ruhig stehen, hier wird nicht kontrolliert.
