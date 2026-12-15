# Begriffe und Abkürzungen

Dieses Lexikon definiert zentrale Begriffe im Softwareprojekt FreeparkMD.  
Es dient als gemeinsame Grundlage für Anforderungen, Architektur, Tests und Projektdokumentation.

## Begriffsabstimmungen

| Begriff | Bedeutung im Projekt |
|---|---|
| Kostenlose Parkmöglichkeit | Von einem Nutzer als kostenfrei eingeschätzter Parkort. Die Meldung bestätigt weder eine rechtliche Parkberechtigung noch einen aktuell freien Stellplatz. |
| Meldung / Parkplatzmeldung | Ein gemeldeter geografischer Punkt mit Meldungs-ID, Installations-ID, Koordinaten und serverseitigem Zeitstempel. Eine Meldung entspricht nicht zwingend einem einzelnen Stellplatz. |
| Meldungs-ID | Eindeutige Kennung eines Meldevorgangs. Sie bleibt beim erneuten Übertragen desselben Vorgangs unverändert. |
| Installations-ID | Zufällig erzeugte, lokal gespeicherte Kennung einer App-Installation. Sie ist kein Benutzerkonto und identifiziert nicht zuverlässig eine natürliche Person. |
| Gemeinschaftliche Meldungen | Zentral gespeicherte Meldungen aller Installationen. Sie können ohne eigene Meldung und ohne Standortfreigabe abgerufen werden. |
| Erneute Übertragung / Retry | Derselbe Meldevorgang wird mit unveränderter Meldungs-ID und unverändertem Inhalt nochmals gesendet, etwa nach einem Verbindungsfehler. |
| Neue Meldung / wiederholte Meldung | Ein neuer Meldevorgang mit neuer Meldungs-ID. Auch bei gleichen Koordinaten wird er anhand der Regel gegen wiederholte Meldungen geprüft. |
| Sperrradius | Geografischer Abstand, innerhalb dessen einschließlich der Grenze eine neue Meldung derselben Installation abgelehnt wird. Meldungen anderer Installationen bleiben möglich. Der Wert ist konfigurierbar; dokumentierter Stand: 30 Meter. |
| Marker / Meldungspunkt | Darstellung einer einzelnen Meldung auf der Karte. Mehrere Meldungen mit identischen Koordinaten können sich überlagern. |
| Hotspot / Cluster | Zusammengefasste Darstellung räumlich naher Meldungen. Die angezeigte Zahl zählt Meldungen, keine freien Stellplätze. Die einzelnen Datensätze bleiben erhalten. |
| Clusterradius | Abstand für die grafische Gruppierung von Kartenpunkten. Dokumentierter Stand: 50 Bildschirmpixel. Der entsprechende geografische Abstand verändert sich mit der Zoomstufe. |
| Zeitstempel | Vom Backend erzeugter UTC-Zeitpunkt der Speicherung. Er bezeichnet nicht den Zeitpunkt einer bestätigten Parkplatzverfügbarkeit. |
| Produktversion | Git-Commit, auf dessen Stand eine Implementierung oder ein Test dokumentiert wird. Zusätzliche lokale Änderungen werden gesondert angegeben. |

## Wichtige Abgrenzungen

- **Nutzer und Installation:** Die technische Begrenzung neuer Meldungen gilt pro App-Installation, nicht pro Mensch.
- **Sperrradius und Clusterradius:** Der Sperrradius wird im Backend in Metern geprüft. Der Clusterradius steuert die Darstellung in der App in Bildschirmpixeln.
- **Retry und neue Meldung:** Ein Retry behält Meldungs-ID und Inhalt bei. Ein neuer Meldevorgang erhält eine neue Meldungs-ID und unterliegt der Sperrradiusprüfung.
- **Meldungsanzahl und Stellplatzanzahl:** Die Anzahl eines Clusters beschreibt gespeicherte Meldungen, nicht die Zahl vorhandener oder freier Stellplätze.

## Abkürzungen

| Abkürzung | Bedeutung |
|---|---|
| FA | Funktionale Anforderung – beschreibt eine Funktion des Systems |
| NFA | Nichtfunktionale Anforderung – beschreibt eine Qualität oder Randbedingung |
| UC | Use Case – Anwendungsfall aus Nutzersicht |
| TC | Test Case – Testfall mit Bedingungen, Schritten und erwarteten Ergebnissen |
| UI | User Interface – Benutzeroberfläche |
| API | Application Programming Interface – Programmierschnittstelle; hier zwischen Android-App und Backend |
| UUID | Universally Unique Identifier – Format der Meldungs- und Installationskennungen |
| UTC | Koordinierte Weltzeit – Zeitbasis der serverseitigen Zeitstempel |
| JSON | JavaScript Object Notation – Datenaustauschformat zwischen App und API |
| UML | Unified Modeling Language – Modellierungssprache für die Diagramme |
| OOA | Objektorientierte Analyse – fachliche Beschreibung von Objekten und Beziehungen |
| MPM | Metra-Potenzial-Methode – verwendete Netzplantechnik |
| FAZ / FEZ | Frühester Anfangszeitpunkt / frühester Endzeitpunkt |
| SAZ / SEZ | Spätester Anfangszeitpunkt / spätester Endzeitpunkt |
