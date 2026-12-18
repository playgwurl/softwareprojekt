# Use Cases – Freepark

> **Hinweis zum Ist-Stand.** UC2 und UC5 sind teilweise umgesetzt. Bei UC2 aktualisiert der Nutzer die Karte nach dem Melden über „Aktualisieren“. Bei UC5 fehlt die Anzeige einer laufenden Übertragung. Die offenen Punkte werden in einem Folgeticket erfasst.

Use Cases beschreiben den geplanten Ablauf aus Sicht der Nutzer. Eine Meldung ist ein Hinweis auf eine von Nutzern als kostenlos eingeschätzte Parkmöglichkeit, keine Bestätigung eines aktuell freien oder rechtlich geprüften Stellplatzes.  
**Beschreibung des Soll-Verhaltens**

## UC-1

| Feld | Beschreibung |
|---|---|
| **Titel** | Gemeinschaftliche Meldungen ansehen |
| **Kurzbeschreibung** | Ein Nutzer sieht die gemeinschaftlich gemeldeten Parkmöglichkeiten auf der Karte, ohne selbst etwas melden zu müssen. |
| **Akteure** | Nutzer |
| **Vorbedingung** | Die App ist geöffnet. Für den erfolgreichen Abruf ist das Backend erreichbar. |
| **Beschreibung des Ablaufs** | Der Nutzer öffnet die Kartenansicht. --> Die App ruft gespeicherte Meldungen vom Backend ab. --> Die App zeigt die Meldungen an ihren Positionen auf der Karte an. |
| **Nachbedingung bei Erfolg** | Die verfügbaren gemeinschaftlichen Meldungen sind sichtbar. |
| **Nachbedingung bei Misserfolg** | Die App bleibt bedienbar und zeigt einen Abruffehler an. |
| **Anmerkungen** | Eigene Meldungen und eine Standortberechtigung sind für den Abruf nicht erforderlich. |
| **History** | Entwurf für Meilenstein 1; FA-01, FA-02. |

## UC-2

| Feld | Beschreibung |
|---|---|
| **Titel** | Parkmöglichkeit melden |
| **Kurzbeschreibung** | Ein Nutzer meldet eine Parkmöglichkeit an seiner einmalig erfassten aktuellen Position. |
| **Akteure** | Nutzer |
| **Vorbedingung** | Die App ist geöffnet und die Meldung wird aktiv über den Meldebutton ausgelöst. |
| **Beschreibung des Ablaufs** | 1. Der Nutzer betätigt den Meldebutton.<br>2. Die App prüft beziehungsweise erfragt die Standortberechtigung und erfasst einmalig die aktuelle Position.<br>3. Die App erzeugt eine Meldungs-ID und sendet die Meldung mit der Installations-ID an das Backend.<br>4. Das Backend prüft die Meldung und speichert sie mit Zeitstempel, sofern sie zulässig ist.<br>5. Die App zeigt den Erfolg an und aktualisiert die Kartenansicht. |
| **Nachbedingung bei Erfolg** | Die Meldung ist zentral gespeichert und für alle Nutzer abrufbar. |
| **Nachbedingung bei Misserfolg** | Es wird keine neue Meldung gespeichert; die App zeigt den Grund beziehungsweise einen Fehler an. |
| **Anmerkungen** | Die Position wird nicht auf Eignung als Parkplatz geprüft. Gültigkeit der Koordinaten und Lage innerhalb der Stadtgrenze Magdeburgs werden geprüft. |
| **History** | Entwurf für Meilenstein 1; FA-03 bis FA-07. |

## UC-3

| Feld | Beschreibung |
|---|---|
| **Titel** | Erneute Meldung behandeln |
| **Kurzbeschreibung** | Der Nutzer meldet eine weitere Parkmöglichkeit oder sendet eine offene Meldung erneut. |
| **Akteure** | Nutzer |
| **Vorbedingung** | Die App ist geöffnet. |
| **Beschreibung des Ablaufs** | 1. Der Nutzer tippt auf den Meldebutton.<br>2. Die App sendet eine offene Meldung erneut oder meldet die aktuelle Position als neuen Punkt.<br>3. Wurde dieselbe Meldung schon gespeichert, bestätigt das System sie erneut. Eine neue Meldung wird abgelehnt, wenn dieselbe App-Installation bereits einen Punkt im Sperrradius gemeldet hat. Andernfalls wird die neue Meldung gespeichert, sofern sie zulässig ist.<br>4. Die App zeigt die Bestätigung oder Ablehnung an. |
| **Nachbedingung bei Erfolg** | Die Meldung ist einmal gespeichert. |
| **Nachbedingung bei Misserfolg** | Eine abgelehnte Meldung erzeugt keinen weiteren Eintrag. |
| **Anmerkungen** | Der Sperrradius ist anpassbar. Aktuell werden 30 m einschließlich der Grenze erprobt. Meldungen anderer App-Installationen zählen bei dieser Prüfung nicht mit. Zur Rückmeldung bei einer unklaren Übertragung siehe UC-5.
| **History** | Entwurf für Meilenstein 1, für Meilenstein 3 konkretisiert. FA-08, FA-11. |

## UC-4

| Feld | Beschreibung |
|---|---|
| **Titel** | Hotspots ansehen |
| **Kurzbeschreibung** | Ein Nutzer erkennt Häufungen räumlich naher Meldungen auf der Karte. |
| **Akteure** | Nutzer |
| **Vorbedingung** | Meldungen wurden geladen; für einen Hotspot liegen mehrere räumlich nahe Meldungen vor. |
| **Beschreibung des Ablaufs** | 1. Der Nutzer betrachtet die Kartenansicht.<br>2. Die App fasst nahe Meldungen für die Darstellung zu Hotspots zusammen.<br>3. Die App zeigt die Häufung mit Anzahl oder Stärke an.<br>4. Der Nutzer kann die einzelnen Meldungen weiterhin nachvollziehen. |
| **Nachbedingung bei Erfolg** | Hotspots und die zugrunde liegenden einzelnen Meldungen sind erkennbar. |
| **Nachbedingung bei Misserfolg** | Liegen keine geeigneten Häufungen vor, zeigt die App die vorhandenen Einzelmeldungen ohne Hotspot an. |
| **Anmerkungen** | Ein Hotspot zeigt Nutzermeldungen, keine aktuell freien Stellplätze oder geprüfte Parkberechtigung. Die Gruppierung nutzt derzeit 50 Bildschirmpixel bis Zoomstufe 14; sie ist unabhängig vom Sperrradius in Metern. |
| **History** | Entwurf für Meilenstein 1; FA-02, FA-09. |

## UC-5

| Feld | Beschreibung |
|---|---|
| **Titel** | Rückmeldung zum Meldevorgang erhalten |
| **Kurzbeschreibung** | Ein Nutzer erkennt, ob seine Meldung übertragen und gespeichert wurde oder ob ein Fehler aufgetreten ist. |
| **Akteure** | Nutzer |
| **Vorbedingung** | Ein Meldevorgang wurde ausgelöst. |
| **Beschreibung des Ablaufs** | 1. Die App zeigt an, dass die Meldung übertragen wird.<br>2. Das Backend beantwortet die Anfrage oder die Übertragung schlägt fehl.<br>3. Die App zeigt Erfolg, Ablehnung oder einen Übertragungsfehler verständlich an.<br>4. Bei einem Übertragungsfehler kann der Nutzer denselben Meldevorgang erneut senden. |
| **Nachbedingung bei Erfolg** | Der Nutzer erhält die Bestätigung einer erfolgreich gespeicherten Meldung. |
| **Nachbedingung bei Misserfolg** | Der Nutzer sieht, dass keine neue Meldung bestätigt wurde, und kann einen Übertragungsfehler erneut versuchen. |
| **Anmerkungen** | Beim erneuten Senden desselben Vorgangs bleiben Meldungs-ID und Meldungsinhalt gleich. Eine fachliche Ablehnung wird durch bloßes erneutes Senden nicht umgangen. |
| **History** | Entwurf für Meilenstein 1; FA-08, FA-10. |
