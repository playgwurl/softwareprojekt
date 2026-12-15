# Ticket 13 – Rückmeldung und Fehlerbehandlung

**Teststand:** Branch `FehlerUI_Ticket13`, ausgehend von Commit `08bd258`. Die Änderungen für Ticket 13 waren zum Testzeitpunkt noch nicht committet.

**Testumgebung:** Android-Emulator „Medium Phone“ mit API 37, lokal laufendes ASP.NET-Core-Backend und SQLite-Datenbank. Die App erreichte die API über `http://10.0.2.2:5244/api/meldungen`. Die Tests verwendeten eine bereits vorhandene Datenbank mit früheren Meldungen.


## Sendezustand und bestätigte Speicherung

![Sendezustand vor der späteren Farbanpassung](<image/Ticket13_Tests/Screenshot%202026-12-15%20114625.png>)

Der Screenshot zeigt den Sendezustand vor der Farbanpassung; der Text war dabei schwer lesbar.

**Durchführung:** Für die Sichtprüfung wurde vorübergehend im Hintergrundthread vor dem Senden eine Verzögerung von zehn Sekunden eingefügt und die App erneut gestartet. Während einer Meldung wurde der Button beobachtet. Die Verzögerung wurde nach dem Test wieder entfernt. Anschließend wurde die Lesbarkeit des deaktivierten Buttons verbessert. Für einen erfolgreichen Meldevorgang wurde der Emulator auf etwa `52.1300, 11.6300` gesetzt und eine Meldung gesendet. Danach wurde die Karte aktualisiert.

**Beobachtung:** Während der künstlich verlängerten Übertragung zeigte der deaktivierte Button „Meldung wird gesendet …“. Nach der Farbanpassung war der Zustand besser lesbar. Die bestätigte Meldung zeigte „Parkmöglichkeit erfolgreich gemeldet“; nach dem Aktualisieren war ein roter Punkt im Bereich des gewählten Standorts sichtbar.

**Ergebnis:** Bestanden. Die Verzögerung diente nur der Sichtprüfung und ist nicht Teil der endgültigen Implementierung.

![Erfolgreiche Meldung](<image/Ticket13_Tests/Screenshot%202026-12-15%20110559.png>)

![Meldung nach Aktualisierung auf der Karte](<image/Ticket13_Tests/Screenshot%202026-12-15%20110633.png>)

## Fachliche Ablehnungen

### Meldung innerhalb des Sperrradius

![Hinweis auf eine bereits gemeldete Parkmöglichkeit in der Nähe](<image/Ticket13_Tests/Screenshot%202026-12-15%20110312.png>)

**Durchführung:** Am Standort einer früheren Meldung derselben App-Installation wurde erneut der Meldebutton gedrückt.

**Beobachtung:** Das Backend lehnte die Meldung ab. Die App wertete den Fehlercode `MELDUNG_IN_DER_NAEHE` aus und zeigte „Von dieser App wurde in der Nähe bereits eine Parkmöglichkeit gemeldet.“ Die Karte blieb sichtbar.

**Ergebnis:** Bestanden.

### Meldung außerhalb Magdeburgs

![Abgeschnittener Hinweis vor der Kürzung](<image/Ticket13_Tests/Screenshot%202026-12-15%20110736.png>)

![Vollständiger Hinweis nach der Kürzung](<image/Ticket13_Tests/Screenshot%202026-12-15%20110932.png>)

**Durchführung:** Der Emulatorstandort wurde auf `52.5200, 13.4050` in Berlin gesetzt und eine Meldung ausgelöst.

**Beobachtung:** Die Meldung wurde abgelehnt. Nach Kürzung der Rückmeldung war „Nur in Magdeburg melden. Bitte Standort prüfen.“ vollständig sichtbar. Die ursprüngliche längere Toast-Nachricht war im Emulator abgeschnitten.

**Ergebnis:** Bestanden.

## Netzwerkfehler und Wiederholung

![Rückmeldung bei fehlgeschlagener Übertragung](<image/Ticket13_Tests/Screenshot%202026-12-15%20111232.png>)

**Durchführung:** Der Emulator wurde auf einen Standort innerhalb Magdeburgs gesetzt. Anschließend wurden Flugmodus eingeschaltet und WLAN deaktiviert; eine Meldung wurde ausgelöst. Danach wurde die Verbindung wiederhergestellt und der Meldebutton erneut gedrückt.

**Beobachtung:** Im Offlinezustand erschien „Übertragung fehlgeschlagen. Bitte erneut versuchen.“ Die App blieb geöffnet. Nach Wiederherstellung der Verbindung zeigte die App eine Erfolgsmeldung.

**Ergebnis:** Bestanden für den beobachteten Fehler- und Wiederholungsablauf.

## Standortdienst und Berechtigung

### Standortdienst ausgeschaltet

![Hinweis bei ausgeschaltetem Standortdienst](<image/Ticket13_Tests/Screenshot%202026-12-15%20113943.png>)

![Erneuter Versuch nach dem Einschalten des Standortdienstes](<image/Ticket13_Tests/Screenshot%202026-12-15%20114025.png>)

**Durchführung:** In den Android-Einstellungen wurde unter „Location“ der Schalter „Use location“ ausgeschaltet. Danach wurde in der App der Meldebutton gedrückt. Anschließend wurde der Standortdienst wieder aktiviert und erneut gemeldet.

**Beobachtung:** Bei ausgeschaltetem Standortdienst erschien „Bitte Standort einschalten“. Nach dem Einschalten konnte die App erneut einen Standort ermitteln und das Backend erreichen; dieses meldete für den verwendeten Standort eine Meldung in der Nähe.

**Ergebnis:** Bestanden. Das erneute Versuchen erfolgte ohne manuell ausgelösten App-Neustart.

### Standortberechtigung verweigert

![Hinweis bei verweigerter Standortberechtigung](<image/Ticket13_Tests/Screenshot%202026-12-15%20112444.png>)

![Erneuter Versuch nach Wiederherstellung der Standortberechtigung](<image/Ticket13_Tests/Screenshot%202026-12-15%20112541.png>)

**Durchführung:** Unter Android-Einstellungen → Apps → FreeparkMD → Permissions → Location wurde die Berechtigung verweigert. Der Meldebutton wurde gedrückt und die Berechtigung anschließend wieder erlaubt. Danach wurde erneut gemeldet.

**Beobachtung:** Die App zeigte „Zum Melden bitte genauen Standort erlauben.“ Nach Wiederherstellung der genauen Standortberechtigung erreichte die App das Backend und zeigte für den verwendeten Standort die Ablehnung wegen einer Meldung in der Nähe.

**Ergebnis:** Bestanden für die angezeigte Rückmeldung und den erneuten Versuch.

## Ausstehende Meldung ohne Standortberechtigung wiederholen

![Übertragungsfehler vor der Wiederholung ohne Berechtigung](<image/Ticket13_Tests/Screenshot%202026-12-15%20112822.png>)

![Erfolg der Wiederholung ohne Standortberechtigung](<image/Ticket13_Tests/Screenshot%202026-12-15%20113224.png>)

**Durchführung:** Bei Standort `52.1400, 11.6300` wurde im Flugmodus eine Meldung ausgelöst. Nach dem Übertragungsfehler wurde die Standortberechtigung entzogen und die Verbindung wiederhergestellt. Der gespeicherte ausstehende Request wurde über die App-Daten des Debug-Builds eingesehen. Nach erneutem Installieren des geänderten Builds wurde der Meldebutton bei weiterhin entzogener Berechtigung gedrückt. Anschließend wurde die API nach der zuvor gespeicherten Meldungs-ID abgefragt.

**Beobachtung:** Der ausstehende Request enthielt die Meldungs-ID `b9c2d0af-56c7-40d8-a18d-9ceedfa35286` und die Koordinaten `52.14, 11.63`. Der erneute Versuch zeigte eine Erfolgsmeldung, ohne erneut eine Standortberechtigung anzufordern. Der API-Abruf lieferte zu dieser ID dieselben Koordinaten.

**Ergebnis:** Bestanden für die Wiederholung der ausstehenden Meldung ohne Standortberechtigung sowie den Vergleich von ID und Koordinaten. Der API-Abruf enthält keine Installations-ID; dieses Feld wurde über den Abruf nicht erneut verglichen.

## Unklare Bestätigung und doppelte Übertragung

![Offlinefehler vor der simulierten unklaren Bestätigung](<image/Ticket13_Tests/Screenshot%202026-12-15%20113453.png>)

![Erfolg nach Wiederholung einer bereits gespeicherten Meldung](<image/Ticket13_Tests/Screenshot%202026-12-15%20113643.png>)

**Durchführung:** Bei Standort `52.1450, 11.6300` wurde im Flugmodus eine Meldung ausgelöst. Der ausstehende Request wurde aus den App-Daten des Debug-Builds ausgelesen. Anschließend wurden dieselbe Meldungs-ID, Installations-ID und Koordinaten vom Computer aus per POST an die lokale API gesendet. Nachdem die API „gespeichert“ bestätigt hatte, wurde die Emulatorverbindung wiederhergestellt und die ausstehende Meldung in der App erneut gesendet. Die abgerufenen Meldungen wurden nach der betreffenden ID gezählt.

**Beobachtung:** Die App zeigte beim Wiederholungsversuch „Parkmöglichkeit erfolgreich gemeldet“. Für die Meldungs-ID `dafbc1c7-6bb7-4005-a628-4cafc875861d` ergab die Zählung `1`.

**Ergebnis:** Bestanden für das simulierte Szenario einer ausstehenden Meldung, die bereits mit gleichem Inhalt auf dem Server gespeichert war. Der Verlust einer echten Serverantwort wurde nicht technisch erzwungen.

## Simulierte HTTP-500-Antwort

![Hinweis bei der im App-Code simulierten HTTP-500-Antwort](<image/Ticket13_Tests/Screenshot%202026-12-15%20115212.png>)

![Erfolg nach Wiederherstellung des echten Sendeaufrufs](<image/Ticket13_Tests/Screenshot%202026-12-15%20115348.png>)

**Durchführung:** Im Android-Code wurde der tatsächliche Sendeaufruf vorübergehend durch `SendResponse(500)` ersetzt. Die App wurde gestartet und eine Meldung ausgelöst. Anschließend wurde der echte Sendeaufruf wiederhergestellt, die App erneut gestartet und der Meldebutton noch einmal gedrückt.

**Beobachtung:** Auf die simulierte Antwort zeigte die App „Keine Bestätigung. Zum Wiederholen erneut tippen“. Nach Wiederherstellung des echten Sendeaufrufs zeigte der Wiederholungsversuch eine Erfolgsmeldung.

**Ergebnis:** Das Verhalten der App für eine intern simulierte Antwort wurde geprüft. Eine tatsächliche HTTP-500-Antwort über die Netzwerkverbindung und die anschließende Wiederholung ohne App-Neustart wurden noch nicht geprüft.


