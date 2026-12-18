# Funktionale und nichtfunktionale Anforderungen

**Projekt:** Android-App für kostenlose Parkmöglichkeiten in Magdeburg  
**Status:** Vorschläge zur Abstimmung. **Kern** = für die erste Version empfohlen; **Optional** = mögliche Erweiterung.

## Zuordnung zum MPM-Netzplan

| Requirement | MPM-Arbeitspaket(e) |
|---|---|
| FA-01 Karte anzeigen | C |
| FA-02 Gemeinschaftliche Meldungen anzeigen | D, F |
| FA-03 Standortberechtigung behandeln | E |
| FA-04 Standort erfassen | E |
| FA-05 Parkmöglichkeit melden | E |
| FA-06 Meldungen prüfen | D |
| FA-07 Meldungen speichern | B, D |
| FA-08 Doppelte Übertragungen erkennen | E, G |
| FA-09 Hotspots darstellen | H |
| FA-10 Rückmeldung geben | E, J |
| FA-11 Wiederholte Meldungen begrenzen | G |
| NFA-01 Einfache Bedienung | C, J |
| NFA-02 Reaktionsgeschwindigkeit | D, F, J |
| NFA-03 Robustheit | E, J |
| NFA-04 Datenbeständigkeit | B, D, J |
| NFA-05 Datensparsamkeit | E, J |
| NFA-06 Sicherheit | B, D, J |
| NFA-07 Verständliche Darstellung | H, J |
| NFA-08 Android-Kompatibilität | C, E, J |
| NFA-09 Wartbarkeit und Nachvollziehbarkeit | A, B, C, D, K |

Die Inhalte der Arbeitspakete stehen in [Anforderungen zum MPM-Netzplan](Requirements_zum_MPM_Netzplan.md).

## Funktionale Anforderungen (FA)

Funktionale Anforderungen beschreiben, **was** das System leisten soll: seine konkreten Aufgaben, Dienste und Funktionen. Dazu gehören die Verarbeitung von Eingaben, die Ausgaben und das Verhalten in bestimmten Situationen.

| ID | Anforderung | Beschreibung | Umfang |
|---|---|---|---|
| FA-01 | Karte anzeigen | Die App zeigt eine Karte von Magdeburg, die Nutzer verschieben und zoomen können. | Kern |
| FA-02 | Gemeinschaftliche Meldungen anzeigen | Die App ruft die gemeinschaftlich gesammelten Parkplatzmeldungen aller Nutzer vom Backend ab und stellt sie an ihrer Position auf der Karte dar. Nutzer können diese auch ansehen, ohne selbst eine Meldung abgegeben zu haben. | Kern |
| FA-03 | Standortberechtigung behandeln | Die App fragt vor der Standorterfassung nach der Berechtigung. Bei Ablehnung bleibt die Kartenansicht nutzbar. | Kern |
| FA-04 | Standort erfassen | Bei einer aktiv ausgelösten Meldung erfasst die App einmalig den aktuellen Standort. Ist kein geeigneter Standort verfügbar, wird keine Meldung übermittelt. | Kern |
| FA-05 | Parkmöglichkeit melden | Nutzer können über einen Button eine kostenlose Parkmöglichkeit am erfassten Standort an das Backend melden. | Kern |
| FA-06 | Meldungen prüfen | Das Backend prüft Meldungen auf vollständige Daten und gültige Koordinaten. Meldungen sind nur innerhalb der offiziellen Stadtgrenze Magdeburgs einschließlich aller Stadtteile zulässig. Standorte außerhalb sowie unvollständige oder ungültige Meldungen werden abgelehnt und nicht gespeichert. Offizielle Grenzdatenquelle, Datenstand und Behandlung von Punkten exakt auf der Grenze werden vor der Umsetzung in Ticket05 festgelegt; der Schnittstellenvertrag steht in [Ticket02 – Schnittstellen](../TicketDocumentary/Ticket02_Schnittstellen.md). | Kern |
| FA-07 | Meldungen speichern | Das Backend speichert gültige Meldungen mit Position und Zeitstempel zentral und stellt sie allen Nutzern zum Abruf bereit. | Kern |
| FA-08 | Doppelte Übertragungen erkennen | Die App erzeugt für jeden neuen Meldevorgang eine eindeutige technische Meldungs-ID und übermittelt sie zusammen mit der Position. Bei erneuten Übertragungsversuchen desselben Vorgangs bleiben ID und Meldungsinhalt unverändert. Das Backend speichert pro Meldungs-ID höchstens einen Datensatz. Ob ein neuer Meldevorgang zulässig ist, richtet sich zusätzlich nach FA-11. | Kern |
| FA-09 | Hotspots darstellen | Räumlich nahe Meldungen werden zusammengefasst. Ihre Anzahl wird durch eine Zahl oder die Stärke der Darstellung erkennbar. | Kern |
| FA-10 | Rückmeldung geben | Die App zeigt an, ob eine Meldung übertragen wird, erfolgreich gespeichert wurde oder ein Fehler aufgetreten ist. Bei Fehlern kann der Nutzer erneut versuchen. | Kern |
| FA-11 | Wiederholte Meldungen begrenzen | Die App verwendet eine dauerhaft lokal gespeicherte, zufällig erzeugte Installations-ID; ein Benutzerprofil ist nicht erforderlich. Bei einer neuen Meldungs-ID prüft das Backend, ob bereits eine Meldung derselben Installations-ID innerhalb eines festgelegten Radius um den neuen Meldepunkt gespeichert ist. In diesem Fall wird die neue Meldung abgelehnt. Entscheidend ist der Abstand zwischen den Meldepunkten; eine bloße Überschneidung ihrer Radien reicht für eine Ablehnung nicht aus. Meldungen anderer Installationen am selben Ort bleiben möglich. Der Radius ist entwicklerseitig konfigurierbar; der aktuelle Erprobungswert beträgt 30 m. Ziel ist eine anhand von Nutzungserfahrungen anpassbare Begrenzung räumlicher Mehrfachmeldungen. Details und Prüfkriterien stehen im Abschnitt „Konfigurierbare Radiusregel“. | Kern |

## Nichtfunktionale Anforderungen (NFA)

Nichtfunktionale Anforderungen beschreiben, **wie** das System arbeiten soll. Sie legen Qualitätsmerkmale und Eigenschaften fest, etwa Geschwindigkeit, Zuverlässigkeit, Bedienbarkeit, Sicherheit, Wartbarkeit und Kompatibilität.

| ID | Anforderung | Beschreibung | Umfang |
|---|---|---|---|
| NFA-01 | Einfache Bedienung | Kartenansicht und Meldebutton sind direkt auf der Hauptansicht erreichbar.| Kern |
| NFA-02 | Reaktionsgeschwindigkeit | Die Oberfläche bleibt während Netzwerkzugriffen bedienbar. Als vorläufiges Ziel sollen Abruf und Speicherung bei stabiler Verbindung jeweils innerhalb von 2 Sekunden beantwortet werden. | Kern |
| NFA-03 | Robustheit | Fehlende Internetverbindung, verweigerte Berechtigungen und Serverfehler führen nicht zum Absturz. Nach Behebung ist die Nutzung ohne Neustart möglich. | Kern |
| NFA-04 | Datenbeständigkeit | Erfolgreich gespeicherte Meldungen bleiben nach einem Neustart von App und Backend erhalten. Eine Speicherung wird erst nach ihrem erfolgreichen Abschluss bestätigt. | Kern |
| NFA-05 | Datensparsamkeit | Die App erfasst den Standort nur für aktiv ausgelöste Meldungen. Sie erstellt keine Bewegungsprofile und führt keine Hintergrundortung durch. | Kern |
| NFA-06 | Sicherheit | Die Kommunikation mit dem Backend erfolgt verschlüsselt. Datenbankzugänge und private Schlüssel werden nicht im App-Code oder Repository hinterlegt. | Kern |
| NFA-07 | Verständliche Darstellung | Hotspots sind als Häufung von Nutzermeldungen erkennbar. Die Darstellung behauptet weder aktuell freie Stellplätze noch eine geprüfte Parkberechtigung. | Kern |
| NFA-08 | Android-Kompatibilität | Kartenansicht, Standorterfassung und Meldevorgang funktionieren auf den gemeinsam festgelegten Android-Versionen und Testgeräten. | Kern |
| NFA-09 | Wartbarkeit und Nachvollziehbarkeit | Oberfläche, Fachlogik und Datenzugriff sind getrennt strukturiert. Einrichtung, Schnittstellen und zentrale Entscheidungen sind so dokumentiert, dass andere Teammitglieder das System starten und erklären können. | Kern |

# Einordnungen:
- Kostenlos: Parkplätze, die der Nutzer als kostenfrei empfindet. Ähnlich wie bei der Blitzer app geht der Mensch davon aus, aus Erfahrung, Vorwissen oder Infos dort befände sich ein Blitzer. Nach gleichem Ansatz verfolgen wir die Nutzung von Parkplätzen. Der Nutzer weiß hier kann ich ruhig stehen, hier wird nicht kontrolliert.

## Konfigurierbare Radiusregel (FA-11)

Der Sperrradius R ist eine zentral konfigurierbare positive ganze Zahl in Metern (`Reporting:RepeatRadiusMeters` in `Backend/appsettings.json`). 30 m sind der aktuelle Erprobungswert, kein dauerhaft festgelegter Optimalwert. Entwickler können R anhand von Nutzungserfahrungen anpassen, um nützliche gemeinschaftliche Meldungen zu ermöglichen und räumliche Mehrfachmeldungen derselben Installation zu begrenzen. Änderungen gelten nach Backend-Neustart für neue Meldevorgänge; vorhandene Meldungen bleiben erhalten. Eine automatische Anpassung oder Einstellung durch App-Nutzer ist nicht implementiert. Die Regel erschwert wiederholte Meldungen, garantiert aber keinen vollständigen Missbrauchsschutz.

- Prüfkriterium: Bei aktivem R wird eine neue Meldung derselben Installation mit Abstand <= R abgelehnt; bei Abstand > R und erfüllten übrigen Regeln gespeichert.
- Prüfkriterium: Derselbe Abstand von 25 m wird bei R = 30 m abgelehnt und nach Neustart mit R = 20 m zugelassen (jeweils isolierte Testdaten).
- Identischer Retry und Meldungen anderer Installationen bleiben von dieser Radiusablehnung ausgenommen.
- Abgrenzung FA-09: Der Clusterradius der Kartendarstellung beträgt derzeit 50 Bildschirmpixel bis Cluster-Zoomstufe 14 und ist keine geografische Sperrregel.
