# Ticket02 – Anforderungen und Schnittstellen

Diese Doku hält fest, welche Anforderungen und Schnittstellen während der
Bearbeitung abgestimmt wurden. Bearbeitet wird
[Ticket02](../Tickets/Ticket02_Anforderungen_und_Schnittstellen.md).

Stand: 04.11.2026. Die Schnittstellenkonzeption ist dokumentiert;
offene Umsetzungsentscheidungen sind den nachfolgenden Tickets zugeordnet.

## Ausgangslage

- Ticket01 hat das startbare Grundgerüst aus Android-App, Backend und SQLite bereitgestellt.
- Anforderungen und Architekturdiagramme sind bereits vorhanden.
- Fachliche Endpunkte für das Speichern und Abrufen von Meldungen sind noch umzusetzen.

Für das Senden und Abrufen von Parkplatzmeldungen werden die Daten, Prüfungen,
Antworten und Zuständigkeiten zwischen Android-App, Backend und Datenbank
beschrieben. Die technische Umsetzung erfolgt in den nachfolgenden Tickets.

Grundlagen sind [Ticket 02](../Tickets/Ticket02_Anforderungen_und_Schnittstellen.md),
der [Anforderungskatalog](../Projectplan/RequirementsEngineering_Entwurf.md)
und das [Ablaufdiagramm zum Melden](../Architecture/Parkmoeglichkeit_melden.puml).

## Bisher durchgeführt

| Schritt | Ergebnis |
|---|---|
| Anforderungen und Ablaufdiagramme gelesen | Meldevorgang, Prüfung, Speicherung und erneutes Senden anhand der bestehenden Dokumentation eingeordnet. |
| Standorterfassung abgestimmt | Die App verwendet beim Melden den aktuellen Standort. Straßenauswahl und Notiz sind vorerst nicht vorgesehen. |
| Benötigte Daten eingeordnet | Die App sendet Meldungs-ID, Installations-ID und Koordinaten. Das Backend ergänzt den Zeitstempel. |
| Erneute Übertragung besprochen | Derselbe Meldevorgang behält beim erneuten Senden seine IDs und Koordinaten, damit kein zusätzlicher Datensatz entsteht. |
| Request zum Melden festgelegt | `POST /api/meldungen` überträgt die vier Pflichtfelder `meldungId`, `installationId`, `breitengrad` und `laengengrad`. |
| Datenformate abgestimmt | Beide IDs sind zufällig erzeugte UUIDs. Koordinaten sind JSON-Zahlen mit geografischen Wertebereichen. Das Backend erzeugt den Zeitstempel in UTC. |
| Erfolgsfälle abgestimmt | Eine neue Speicherung und die erneute Übertragung einer bereits gespeicherten Meldung führen in der App zu einer Erfolgsanzeige. Beim erneuten Senden entsteht kein weiterer Datensatz. |
| Fehlerantworten abgestimmt | Ungültige Eingaben: `400`; Standort außerhalb Magdeburgs: `422`; Radius- oder ID-Konflikt: `409`; interner Speicherfehler: `500`. |
| JSON-Fehlerstruktur festgelegt | Fehlerantworten enthalten die Zeichenketten `fehlercode` und `nachricht`; feste Fehlercodes unterscheiden insbesondere die beiden `409`-Fälle. |
| Abruf für die Karte abgestimmt | `GET /api/meldungen` liefert eine JSON-Liste mit Meldungs-ID, Koordinaten und Zeitstempel ohne Installations-ID. Ohne Meldungen wird `[]` geliefert. |
| Räumlichen Gültigkeitsbereich abgestimmt | Meldungen sind nur im Gebiet der offiziellen Stadtgrenze Magdeburgs einschließlich aller Stadtteile zulässig. Das Backend prüft den Standort. |
| Anforderungen abgeglichen | FA-06 beschreibt nun ausdrücklich die offizielle Stadtgrenze einschließlich aller Stadtteile. Das Meldediagramm berücksichtigt diese Prüfung bereits. |
| Schnittstellendokumentation abgeschlossen | Sende- und Abrufvertrag, Erfolgs- und Fehlerantworten sowie Zuständigkeiten sind beschrieben. Offene Umsetzungsentscheidungen bleiben nachvollziehbar zugeordnet. |

## Bisherige Festlegungen

- Der Nutzer meldet eine mögliche kostenlose Parkmöglichkeit über einen Button.
- Die App erfasst dafür einmalig den aktuellen Standort.
- Meldungen sind nur innerhalb der offiziellen Stadtgrenze Magdeburgs
  einschließlich aller Stadtteile zulässig. Das Backend lehnt Standorte außerhalb ab.
- Eine manuelle Straßenauswahl und eine Notiz sind vorerst nicht vorgesehen.
- Ein Benutzerkonto ist nicht erforderlich.
- Für jeden neuen Meldevorgang erzeugt die App eine eindeutige technische Meldungs-ID.
- Die Installations-ID wird einmalig zufällig erzeugt und dauerhaft lokal gespeichert.
- Beim erneuten Übertragen desselben Meldevorgangs bleiben Meldungs-ID,
  Installations-ID und Koordinaten unverändert.
- Das Backend ergänzt beim Speichern einen Zeitstempel.
- Gespeicherte Meldungen stehen allen Nutzern zum Abruf bereit. Die Karte zeigt
  eine neue Meldung an, sobald die App die Meldungen erneut abgerufen hat.
- Die Farbe der Kartenmarkierung ist noch nicht festgelegt.

## Erfolgreicher Meldevorgang

1. Der Nutzer drückt den Meldebutton.
2. Die App prüft die Standortberechtigung und erfasst einmalig den aktuellen Standort.
3. Die App erzeugt eine Meldungs-ID und liest die gespeicherte Installations-ID.
4. Sie sendet beide IDs sowie Breitengrad und Längengrad über HTTPS an das Backend.
5. Das Backend prüft die Pflichtfelder, die Gültigkeit der Koordinaten und ob
   der Standort innerhalb der offiziellen Stadtgrenze Magdeburgs liegt.
6. Es prüft, ob die Meldungs-ID bereits verarbeitet wurde und ob eine neue Meldung
   nach der Regel gegen wiederholte Meldungen zulässig ist.
7. Eine gültige, zulässige neue Meldung wird mit einem Zeitstempel in SQLite gespeichert.
8. Erst nach erfolgreicher Speicherung bestätigt das Backend den Erfolg.
9. Die App zeigt dem Nutzer eine Bestätigung an.
10. Andere Nutzer sehen die Meldung auf der Karte, sobald ihre App die Meldungen
    erneut vom Backend abruft.

## Daten einer Meldung

Die fachlich benötigten Daten, JSON-Feldnamen und Datenformate stehen fest.

| Daten | Zweck | Herkunft |
|---|---|---|
| Meldungs-ID | Erkennt erneute Übertragungen desselben Meldevorgangs | App, neu je Meldevorgang |
| Installations-ID | Ordnet Meldungen derselben Installation für die Radiusprüfung zu | App, dauerhaft lokal gespeichert |
| Breitengrad | Geografische Position | Standortdienst der App |
| Längengrad | Geografische Position | Standortdienst der App |
| Zeitstempel | Zeitpunkt des Eingangs beim Backend | Backend |

Die App sendet die beiden IDs und die Koordinaten als Pflichtangaben.
Der Zeitstempel wird vom Backend ergänzt.

### Datenformate und Gültigkeitsregeln

| Feld / Daten | Format und Regel |
|---|---|
| `meldungId` | JSON-Zeichenkette mit zufällig erzeugter UUID in der Form `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`; neu je Meldevorgang, unverändert beim erneuten Senden. |
| `installationId` | JSON-Zeichenkette mit zufällig erzeugter UUID im selben Format; einmalig erzeugt und dauerhaft lokal gespeichert. |
| `breitengrad` | Endliche JSON-Zahl von einschließlich `-90` bis `90` in Dezimalgrad. |
| `laengengrad` | Endliche JSON-Zahl von einschließlich `-180` bis `180` in Dezimalgrad. |
| Zeitstempel | Vom Backend erzeugter UTC-Zeitpunkt im ISO-8601-Format mit `Z`, beispielsweise `2026-11-04T14:30:00Z`. Der konkrete JSON-Feldname der Antwort wird noch festgelegt. |

Die vier Request-Felder dürfen weder fehlen noch `null` sein. IDs müssen gültige
UUIDs sein; Koordinaten werden als Zahlen und nicht als Zeichenketten übertragen.
Zusätzlich zu den geografischen Wertebereichen muss der Standort im zulässigen
Stadtgebiet Magdeburgs liegen.

## Meldung senden – Request

Die App sendet eine Meldung mit `POST /api/meldungen` an das Backend.
Der Request-Body enthält JSON (`Content-Type: application/json`).
Alle vier Felder sind Pflichtfelder:

```json
{
  "meldungId": "2c71a0a8-6826-4f63-a838-1edc529cb240",
  "installationId": "77acb559-8246-40a0-b796-6b848174d478",
  "breitengrad": 52.1205,
  "laengengrad": 11.6276
}
```

Die Werte dienen als Beispiel. Den Zeitstempel erzeugt das Backend;
die App sendet ihn nicht mit. Bei einem erneuten Übertragungsversuch
desselben Meldevorgangs bleibt der Request-Inhalt unverändert.
Erfolgsfälle und Fehlerantworten sind nachfolgend beschrieben.

## Meldung senden – Erfolgsfälle

| Fall | Verhalten des Backends | Rückmeldung in der App |
|---|---|---|
| Neue, gültige und zulässige Meldung | Speichert die Meldung und bestätigt erst nach erfolgreichem Abschluss die Speicherung. | Beispielsweise: „Parkmöglichkeit erfolgreich gemeldet“. |
| Erneute Übertragung derselben bereits gespeicherten Meldung mit unverändertem Inhalt | Erkennt die Meldungs-ID und bestätigt, dass die Meldung bereits gespeichert ist. Legt keinen weiteren Datensatz an. | Zeigt ebenfalls Erfolg an, da die Meldung bereits angekommen ist. |

Das gilt auch, wenn die ursprüngliche Erfolgsantwort wegen eines
Verbindungsfehlers nicht bei der App angekommen ist und sie den Request erneut
sendet.

| Fall | HTTP-Status | Wert von `status` |
|---|---|---|
| Neu gespeichert | `201 Created` | `gespeichert` |
| Bereits gespeichert, Inhalt unverändert | `200 OK` | `bereits_gespeichert` |

Beide Antworten enthalten `meldungId`, `status` und `zeitstempel`.
Bei erneuter Übertragung wird der ursprüngliche Speicherzeitpunkt zurückgegeben.

```json
{
  "meldungId": "2c71a0a8-6826-4f63-a838-1edc529cb240",
  "status": "gespeichert",
  "zeitstempel": "2026-11-04T14:30:00Z"
}
```

## Meldung senden – Fehlerfälle

| Fall | HTTP-Status | Bedeutung für die App |
|---|---|---|
| Pflichtfeld fehlt, ID oder Koordinaten ungültig | `400 Bad Request` | Meldung wurde abgelehnt; Eingabedaten sind ungültig. |
| Standort außerhalb der offiziellen Stadtgrenze Magdeburgs | `422 Unprocessable Content` | Hinweis: „Meldungen sind nur innerhalb von Magdeburg möglich.“ |
| Neue Meldung derselben Installation innerhalb des Sperrradius | `409 Conflict` | Hinweis, dass diese Installation in der Nähe bereits eine Meldung abgegeben hat. |
| Bereits bekannte Meldungs-ID mit verändertem Inhalt | `409 Conflict` | Kein Erfolg; die ID gehört bereits zu einer anderen gespeicherten Datenkombination. Der vorhandene Datensatz bleibt unverändert. |
| Speicherung schlägt intern fehl | `500 Internal Server Error` | Keine Erfolgsbestätigung; verständlichen Fehlerhinweis und erneuten Versuch anbieten. |

Bei abgelehnten Meldungen wird kein neuer Datensatz angelegt. Interne Fehler
werden nicht als erfolgreiche Speicherung bestätigt. Ein erneuter Versuch
verwendet dieselben IDs und Koordinaten, damit eine eventuell bereits erfolgte
Speicherung nicht zu einem Duplikat führt.

### Einheitliche JSON-Fehlerstruktur

Die beschriebenen Backend-Fehlerantworten enthalten ein JSON-Objekt
(`Content-Type: application/json`) mit zwei Pflichtfeldern vom Typ Zeichenkette:

- `fehlercode`: feste maschinenlesbare Kennung, anhand derer die App den Fehler unterscheidet.
- `nachricht`: verständliche Erklärung des Fehlers.

Der HTTP-Status wird als Status der HTTP-Antwort übertragen und nicht zusätzlich
im JSON wiederholt. Beispiel für `422 Unprocessable Content`:

```json
{
  "fehlercode": "AUSSERHALB_STADTGEBIET",
  "nachricht": "Meldungen sind nur innerhalb von Magdeburg möglich."
}
```

| HTTP-Status | `fehlercode` | `nachricht` |
|---|---|---|
| `400` | `UNGUELTIGE_DATEN` | Die Meldung enthält fehlende oder ungültige Angaben. |
| `422` | `AUSSERHALB_STADTGEBIET` | Meldungen sind nur innerhalb von Magdeburg möglich. |
| `409` | `MELDUNG_IN_DER_NAEHE` | Von dieser App-Installation wurde hier bereits eine Parkmöglichkeit gemeldet. |
| `409` | `MELDUNGS_ID_KONFLIKT` | Diese Meldungs-ID wurde bereits mit anderen Daten verwendet. |
| `500` | `INTERNER_FEHLER` | Die Anfrage konnte wegen eines internen Fehlers nicht abgeschlossen werden. |

Die App wertet den festen Fehlercode aus; sie muss den Nachrichtentext nicht
vergleichen. Interne technische Details werden nicht in der Nachricht ausgegeben.

Fehlende Standortberechtigung und ein nicht verfügbarer Standort werden in der
App behandelt; es wird kein Request gesendet. Bei fehlender Verbindung oder
ausbleibender Antwort zeigt die App einen Hinweis. Eine ausbleibende Antwort
beweist nicht, dass das Backend die Meldung nicht gespeichert hat.

## Meldungen für die Karte abrufen

Beim Öffnen oder Aktualisieren der Karte ruft die App mit
`GET /api/meldungen` über HTTPS die gespeicherten Meldungen ab.
Der Request hat keinen Body. Eine eigene Meldung, ein Benutzerkonto und eine
Standortfreigabe sind für den Abruf nicht erforderlich.

Bei erfolgreichem Abruf antwortet das Backend mit `200 OK` und einer JSON-Liste
(`Content-Type: application/json`). Jeder Eintrag enthält ausschließlich
`meldungId`, `breitengrad`, `laengengrad` und `zeitstempel` in den oben
festgelegten Formaten. Die Installations-ID wird nicht veröffentlicht.

Beispiel:

```json
[
  {
    "meldungId": "2c71a0a8-6826-4f63-a838-1edc529cb240",
    "breitengrad": 52.1205,
    "laengengrad": 11.6276,
    "zeitstempel": "2026-11-04T14:30:00Z"
  }
]
```

Sind keine Meldungen vorhanden, liefert das Backend ebenfalls `200 OK` mit
der leeren Liste `[]`. Die Karte bleibt dann ohne Meldungsmarkierungen nutzbar.
Die App stellt die gelieferten Positionen auf der Karte dar. Aussehen der
Markierungen und Hotspot-Gruppierung werden in den zugehörigen Umsetzungstickets
behandelt.

Bei fehlgeschlagenem Abruf oder nicht erreichbarem Backend zeigt die App einen
Hinweis; die Karte bleibt bedienbar. Ein fehlgeschlagener Abruf darf nicht als
erfolgreicher Abruf einer leeren Liste behandelt werden.

## Zusammenhang mit der Architektur

Die Diagramme beschreiben die Abläufe; dieses Dokument konkretisiert die
übertragenen Daten und Antworten. Änderungen werden miteinander abgeglichen.

| Diagramm | Bezug zur Schnittstelle |
|---|---|
| [Parkmöglichkeit melden](../Architecture/Parkmoeglichkeit_melden.puml) | `POST /api/meldungen`, Eingabe- und Stadtgebietsprüfung sowie Erfolgsantworten `201` und `200`. |
| [Meldung erneut senden](../Architecture/Meldung_erneut_senden.puml) | Unveränderter Request beim erneuten Senden, Erkennung der Meldungs-ID und Radiusprüfung bei neuen Meldungen. |
| [Gemeinschaftliche Meldungen laden](../Architecture/Gemeinschaftliche_Meldungen_laden.puml) | `GET /api/meldungen` liefert Positionen, Meldungs-IDs und Zeitstempel; leere Liste bei fehlenden Meldungen. Abruf benötigt keine Standortfreigabe. |
| [Hotspots darstellen](../Architecture/Hotspots_darstellen.puml) | Verarbeitung abgerufener Meldungen für die Kartenansicht; genaue Gruppierungsregel bleibt Ticket11 zugeordnet. |

## Räumliche Gültigkeit und Ablehnung

Als zulässiges Meldegebiet gilt das gesamte Stadtgebiet Magdeburgs einschließlich
aller Stadtteile gemäß der offiziellen Stadtgrenze. Ein Umkreis um das Zentrum
ersetzt diese Grenze nicht.

Das Backend prüft die übermittelten Koordinaten gegen den Grenzverlauf.
Liegt der Standort außerhalb, wird die Meldung nicht gespeichert. Die App
zeigt einen Hinweis an, beispielsweise: „Meldungen sind nur innerhalb von
Magdeburg möglich.“ Der HTTP-Status ist `422 Unprocessable Content`;
die JSON-Fehlerantwort verwendet `AUSSERHALB_STADTGEBIET` gemäß der obigen Fehlerstruktur.

Diese Festlegung ergänzt die bisherige Koordinatenprüfung aus FA-06.
FA-06 im Anforderungskatalog und das Meldediagramm berücksichtigen die
Stadtgebietsprüfung. Die fachliche Regel ist damit in allen drei Dokumenten enthalten.
Die offizielle Datenquelle, der Datenstand des Grenzverlaufs sowie die Behandlung
von Punkten exakt auf der Grenze werden noch festgelegt.

## Prüfungen laut Anforderungskatalog

- **FA-06:** Unvollständige Daten, ungültige Koordinaten und Standorte außerhalb
  der offiziellen Stadtgrenze Magdeburgs werden abgelehnt und nicht gespeichert.
- **FA-08:** Pro Meldungs-ID wird höchstens ein Datensatz gespeichert. Eine erneute
  Übertragung eines bereits gespeicherten Vorgangs wird als bereits verarbeitet bestätigt.
- **FA-11:** Bei einer neuen Meldungs-ID prüft das Backend, ob bereits eine Meldung
  derselben Installations-ID innerhalb einschließlich des konfigurierten Radius liegt. Ist das der Fall,
  wird die neue Meldung abgelehnt. Meldungen anderer Installationen am selben Ort
  bleiben möglich. Entscheidend ist der Abstand zwischen den Meldepunkten.

## Zuständigkeiten

| Schicht | Verantwortung |
|---|---|
| Android-App | Berechtigung behandeln, Standort erfassen, IDs verwalten, Meldungen senden und abrufen, Rückmeldungen und Kartenmarkierungen anzeigen |
| Backend | Eingaben prüfen, doppelte Übertragungen erkennen, Radiusregel prüfen, Zeitstempel ergänzen, Speicherung veranlassen und API-Antworten liefern |
| SQLite | Meldungen dauerhaft speichern und für Abfragen bereitstellen; technische Eindeutigkeit der Meldungs-ID absichern |

## Offene Schritte und Entscheidungen

- Offizielle Grenzdatenquelle und Datenstand sowie Verhalten exakt auf der
  Grenze vor der technischen Umsetzung der Stadtgrenzenprüfung in Ticket 05 festlegen.
- Datenbankschema und technische Absicherung der Eindeutigkeit (Ticket 03).
- Sperrradius aus Ticket10: konfigurierbarer Erprobungswert, derzeit 30 m; Anpassung nach Nutzungserfahrungen statt dauerhaft festgelegtem Optimalwert.
- Unterstützte Android-Versionen und Testgeräte (Tickets 04 und 15).
- Fehlerdarstellung und erneutes Senden in der App (Ticket 13).

## Vorgemerkte Prüffälle

Diese Prüffälle sind bisher geplant, noch nicht durchgeführt:

- Die gespeicherten Koordinaten stimmen mit den gesendeten Koordinaten überein.
- Eine gespeicherte Meldung wird von einer anderen App-Installation abgerufen
  und an der richtigen Position auf der Karte angezeigt.
- Erneutes Senden desselben Meldevorgangs erzeugt keinen zusätzlichen Datensatz.
- Ein ansonsten gültiger Standort innerhalb Magdeburgs wird bei erfüllten weiteren
  Prüfungen akzeptiert; dabei werden auch äußere Stadtteile berücksichtigt.
- Ein Standort außerhalb der offiziellen Stadtgrenze wird abgelehnt und nicht gespeichert.
- Der erfolgreiche Abruf liefert `200 OK` mit den vier festgelegten Feldern
  je Meldung und ohne Installations-ID; ohne Meldungen wird `[]` geliefert.
- Ein Abruffehler führt zu einem Hinweis und lässt die Karte bedienbar.

## Ergebnis

Der fachliche Meldeablauf und die benötigten Daten sind beschrieben. Die App
verwendet den aktuellen Standort; beim erneuten Senden bleiben die Daten desselben
Meldevorgangs unverändert. Endpunkt und Pflichtfelder zum Senden sind festgelegt.
Datenformate und geografische Wertebereiche sind ebenfalls festgelegt.
Erfolgsantworten und HTTP-Statuscodes der Fehlerfälle sind dokumentiert.
Der Abrufvertrag für die Karte ist beschrieben; Umsetzung erfolgt in Ticket 06.
Die JSON-Fehlerstruktur und die Fehlercodes sind festgelegt; Grenzdetails sind
noch abzustimmen. Es wurde im Rahmen von Ticket02 bisher kein Anwendungscode
implementiert und kein Laufzeittest durchgeführt.

## Konkretisierung der Radiuskonfiguration

Der Sperrradius R ist eine zentral konfigurierbare positive ganze Zahl in Metern (`Reporting:RepeatRadiusMeters` in `Backend/appsettings.json`). 30 m sind der aktuelle Erprobungswert, kein dauerhaft festgelegter Optimalwert. Entwickler können R anhand von Nutzungserfahrungen anpassen, um nützliche gemeinschaftliche Meldungen zu ermöglichen und räumliche Mehrfachmeldungen derselben Installation zu begrenzen. Änderungen gelten nach Backend-Neustart für neue Meldevorgänge; vorhandene Meldungen bleiben erhalten. Eine automatische Anpassung oder Einstellung durch App-Nutzer ist nicht implementiert. Die Regel erschwert wiederholte Meldungen, garantiert aber keinen vollständigen Missbrauchsschutz.
