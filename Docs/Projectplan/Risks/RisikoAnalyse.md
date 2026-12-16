# Risiko Analyse MLS2

## 1. Ungenaue Standorterfassung

### Beschreibung

Zwischen hohen Gebäuden kann die erfasste Position von der tatsächlichen Position abweichen. Dadurch kann eine Meldung auf der falschen Straßenseite oder in einer Nebenstraße erscheinen, obwohl dort andere Parkregeln gelten.

### Analyse & Bewertung

Wir schätzen die Eintrittswahrs. vorläufig als mittel ein. In dicht bebauten Straßen kann die Standortbestimmung ungenau sein, besonders in engen Straßen von Magdeburg.

Die Auswirkung bewerten wir als hoch, weil die richtige Position für die Parkplatzsuche entscheidend ist. Eine falsch platzierte Meldung kann Nutzer zu einer Stelle führen, an der andere Parkregeln gelten. Das Risiko betrifft FA-04 (Standort erfassen) und FA-05 (Parkmöglichkeit melden).

## 2. Falsche/Veraltete Parkplatzmeldungen

### Beschreibung

Das Backend prüft, ob die Koordinaten gültig sind und innerhalb Magdeburgs liegen. Ob dort kostenlos geparkt werden darf, hängt aber von der Meldung und den Regeln vor Ort ab. Falsche Angaben oder spätere Änderungen der Beschilderung können dazu führen, dass Nutzer zu einem inzwischen kostenpflichtigen oder gesperrten Parkplatz fahren.

### Analyse

Wir schätzen die Eintrittswahrs. als hoch ein. Nutzer können eine zeitliche Beschränkung übersehen oder eine Parkregel falsch verstehen. Auch eine ursprüngliche Meldung kann duch eine Baustelle oder geänderte Beschilderung veralten. Das Backend prüft nach FA-06 die Koordinaten und die Stadtgrenze. Diese heißt aber nicht, dass man zu 100% kostenlos parken kann.

Die Auswirkung bewerten wir als hoch. Nutzer können umsonst zu einem gemeldeten Standort fahren und müssen dann weiter nach einem Parkplatz suchen. Passiert das häufiger, sinkt das Vertrauen in die Karte/App.
Eine mögliche Maßnahme wäre den bereits gespeicherten Meldezeitpunkt in der App anzuzeigen. So können Nutzer besser einschätzen, wie aktuell eine Meldung ist.

## 3. Ungeeigneter Radius für Wiederholungsmeldungen

### Beschreibung

Bei einem zu großen Radius kann dieselbe Person zwei tatsächlich getrennte Parkmöglichkeiten in derselben Straße nicht melden. Bei einem zu kleinen Radius kann eine leicht versetzte Meldung zum selben Parkplatz als neuer Standort gespeichert werden.

### Analyse

Wir schätzen die Eintrittswahrs. vorläufig als niedrig ein. Zwei getrennte kostenlose Parkmöglichkeiten können so dicht beieinanderliegen, dass das Backend die zweite Meldung derselben App-Installation als Wiederholung ablehnt. Umgekehrt können die Koordinaten bei zwei Meldungen zum selben Parkplatz leicht voneinander abweichen. Wie oft das passiert, hängt vom gewählten Radius und von der Genauigkeit der Standorterfassung ab.

Die Auswirkung bewerten wir als hoch. Bei einem zu kleinen Radius können Wiederholungsmeldungen die Zahl der Meldungen in einem Hotspot erhöhen. Das Risiko betrifft FA-11 (Wiederholte Meldungen begrenzen).

Eine mögliche Maßnahme wäre mehrere Radiusgrößen zu testen mit zwei Fällen: dieselbe Parkmöglichkeit wird von leicht unterschiedlichen Positionen gemeldet, und zwei benachbarte Parkmöglichkeiten werden mit derselben App-Installation gemeldet. Anhand der Ergebnisse wählen wir einen Radius, der möglichst wenige Wiederholungen durchlässt und möglichst wenige berechtigte Meldungen blockiert.

## 4. Problem beim Zusammenspiel von App und Backend fallen spät auf

### Beschreibung

Wenn App und Backend bspw. bei der Bedeutung einer Antwort auf einen Wiederholungsversuch von unterschiedlichen Annahmen ausgehen, können beide Komponenten einzeln funktionieren und der vollständige Meldevorgang trotzdem scheitern.

### Analyse

Wir schätzen die Eintrittswahrs. vorläufig als mittel ein. Wenn App und Backend zunächst getrennt getestet werden, können unterschiedliche Annahmen über die Bedeutung einer Serverantwort unbemerkt bleiben. Bspw. kann das Backend eine Meldung beim ersten Versuch speichern, während die App wegen eines Verbindungsabbruchs keine Bestätigung erhält. Beim erneuten Senden erkennt das Backend dieselbe Meldungs-ID. Wenn die App die Antwort „bereits gespeichert“ als Fehler interpretiert, zeigt sie dem Nutzer einen Fehlschlag an, obwohl die Meldung gespeichert wurde.

Die Auswirkung bewerten wir als hoch, weil die Rückmeldung zu einer Kernfunktion der App gehört. Nutzer können in diesem Fall den tatsächlichen Status ihrer Meldung nicht erkennen. Das Risiko betrifft FA-08 (Doppelte Übertragungen erkennen) und FA-10 (Rückmeldung geben).
