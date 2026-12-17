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
| Lokale Backend-Adresse im Emulator | `10.0.2.2` verweist aus dem Android-Emulator auf `localhost` des Entwicklungsrechners. `5244` ist der Port des lokalen HTTP-Backends. Die App erreicht die Melde-API unter `http://10.0.2.2:5244/api/meldungen`. |
| Produktversion | Git-Commit, auf dessen Stand eine Implementierung oder ein Test dokumentiert wird. Zusätzliche lokale Änderungen werden gesondert angegeben. |

## Wichtige Abgrenzungen

- **Nutzer und Installation:** Die technische Begrenzung neuer Meldungen gilt pro App-Installation, nicht pro Mensch.
- **Sperrradius und Clusterradius:** Der Sperrradius wird im Backend in Metern geprüft. Der Clusterradius steuert die Darstellung in der App in Bildschirmpixeln.
- **Retry und neue Meldung:** Ein Retry behält Meldungs-ID und Inhalt bei. Ein neuer Meldevorgang erhält eine neue Meldungs-ID und unterliegt der Sperrradiusprüfung.
- **Meldungsanzahl und Stellplatzanzahl:** Die Anzahl eines Clusters beschreibt gespeicherte Meldungen, nicht die Zahl vorhandener oder freier Stellplätze.

## HTTP und HTTPS im Projekt

HTTP und HTTPS verwenden dieselben Anfragen und Statuscodes. HTTPS überträgt HTTP über TLS. Das verschlüsselt die Daten, schützt sie vor Änderungen auf dem Übertragungsweg und ermöglicht der App, den Server anhand seines Zertifikats zu prüfen.

| Verbindung | Protokoll und Grund |
|---|---|
| Android-App → lokale Melde-API | **HTTP** über `http://10.0.2.2:5244/api/meldungen`. Emulator und Backend laufen für den lokalen Test auf demselben Rechner. Der Debug-Build erlaubt dafür unverschlüsseltes HTTP. 
| Android-App → OpenFreeMap | **HTTPS** für den Kartenstil. Die App verwendet die HTTPS-Adresse des externen Kartendienstes. Meldungen werden über die separate Melde-API ausgetauscht. 

Für die Melde-API ist HTTPS als Verschlüsselung der Meldungsdaten vorgesehen. Das Backend hat ein lokales HTTPS-Startprofil. Die App verbindet sich im getesteten Stand über das HTTP-Profil. Der Verschlüsselungsteil von NFA-06 bleibt offen. 

## HTTP-Antworten der Melde-API

Die Tabelle zeigt die implementierten Antworten für `/api/meldungen`. 

| HTTP-Status | Anfrage | Kennung in der Antwort | Bedeutung im Projekt |
|---|---|---|---|
| 200 | GET | – | Der Abruf war erfolgreich. Ohne gespeicherte Meldungen liefert die API eine leere Liste. |
| 200 | POST | `bereits_gespeichert` | Eine identisch erneut gesendete Meldung war bereits gespeichert. Die API gibt den ursprünglichen Zeitstempel zurück. |
| 201 | POST | `gespeichert` | Eine neue Meldung wurde gespeichert. Die API gibt Meldungs-ID und Zeitstempel zurück. |
| 400 | POST | `UNGUELTIGE_DATEN` | Die Meldedaten fehlen oder sind ungültig, etwa bei einem fehlerhaften JSON, einer ungültigen ID oder ungültigen Koordinaten. |
| 409 | POST | `MELDUNG_IN_DER_NAEHE` | Eine frühere Meldung derselben Installation liegt innerhalb oder genau auf der Grenze des Sperrradius. |
| 409 | POST | `MELDUNGS_ID_KONFLIKT` | Die Meldungs-ID wurde bereits mit einer anderen Installations-ID oder anderen Koordinaten verwendet. |
| 422 | POST | `AUSSERHALB_STADTGEBIET` | Der Punkt einer neuen Meldung liegt außerhalb des Stadtgebiets von Magdeburg. |
| 500 | GET oder POST | `INTERNER_FEHLER` | Bei der Verarbeitung des Abrufs oder der Meldung ist ein interner Backend-Fehler aufgetreten. |

### Weitere HTTP-Codes aus den Kartentests

| HTTP-Status | Bedeutung und Vorkommen |
|---|---|
| 403 Forbidden | Der Server verweigert den Zugriff. Dieser Code wurde beim früheren Abruf von Kartenkacheln gemeldet. Die genaue Ursache blieb offen. 
| 404 Not Found | Die angefragte Ressource wurde auf dem Server nicht gefunden. Im Hotspot-Test betraf das die Schriftressource für die Clusterzahlen. 

## PlantUML in den Sequenzdiagrammen

| Schreibweise | Bedeutung |
|---|---|
| `ref over` | Verweist auf einen an anderer Stelle beschriebenen Ablauf. UC4 verweist so auf den Meldungsabruf aus UC1. `over` gibt an, über welchen Beteiligten der Verweis im Diagramm steht. |
| `alt` und `else` | Zeigen alternative Abläufe. Je nach Bedingung wird ein Zweig durchlaufen, etwa Erfolg oder Fehler. |
| `opt` | Markiert einen optionalen Ablauf. Er wird nur durchlaufen, wenn die Bedingung zutrifft, etwa beim erneuten Tippen auf den Meldebutton. |
| `end` | Schließt einen Block wie `alt` oder `opt` ab. |
| `title`, `@startuml`, `@enduml` | Legen den Titel sowie Anfang und Ende der Diagrammquelle fest. |


## Abkürzungen

| Abkürzung | Bedeutung |
|---|---|
| FA | Funktionale Anforderung – beschreibt eine Funktion des Systems |
| NFA | Nichtfunktionale Anforderung – beschreibt eine Qualität oder Randbedingung |
| UC | Use Case – Anwendungsfall aus Nutzersicht |
| TC | Test Case – Testfall mit Bedingungen, Schritten und erwarteten Ergebnissen |
| UI | User Interface – Benutzeroberfläche |
| API | Application Programming Interface – Programmierschnittstelle; hier zwischen Android-App und Backend |
| HTTP | Hypertext Transfer Protocol – Protokoll für Anfragen und Antworten zwischen App und Backend. Im lokalen Emulator-Test wird HTTP ohne Verschlüsselung verwendet. |
| HTTPS | Hypertext Transfer Protocol Secure – HTTP über eine durch TLS geschützte Verbindung. |
| TLS | Transport Layer Security – Sicherheitsprotokoll für die Verbindung zwischen Client und Server. Bei HTTPS verschlüsselt TLS die Daten, schützt sie vor Änderungen auf dem Übertragungsweg und ermöglicht es dem Client, die Identität des Servers anhand seines Zertifikats zu prüfen. |
| UUID | Universally Unique Identifier – Format der Meldungs- und Installationskennungen |
| UTC | Koordinierte Weltzeit – Zeitbasis der serverseitigen Zeitstempel |
| JSON | JavaScript Object Notation – Datenaustauschformat zwischen App und API |
| UML | Unified Modeling Language – Modellierungssprache für die Diagramme |
| OOA | Objektorientierte Analyse – fachliche Beschreibung von Objekten und Beziehungen |
| MPM | Metra-Potenzial-Methode – verwendete Netzplantechnik |
| FAZ / FEZ | Frühester Anfangszeitpunkt / frühester Endzeitpunkt |
| SAZ / SEZ | Spätester Anfangszeitpunkt / spätester Endzeitpunkt |
