# Ticket05 – Tests der API zum Anlegen einer Meldung

Referenz zu [Ticket05](../Tickets/Ticket05_API_Meldung_anlegen.md).

Die Umsetzungsschritte stehen im [Ticket05 – Aufbauprotokoll](Ticket05_Protokoll.md). Konkrete Requests, Antwortformate und Statuscodes werden nach Abgleich mit dem API-Vertrag ergänzt. „Offen“ bedeutet, dass der Test noch nicht durchgeführt wurde.

Zwischenstand vor dem Merge von Ticket03: Die Kompilierung von Request-Modell und Validator ist bestätigt. Der POST-Endpunkt ist noch nicht eingebaut; API- und Datenbanktests stehen aus. Die Bearbeitung wird bis zur Integration von Ticket03 unterbrochen.

| Prüfung | Erwartetes Ergebnis | Stand |
|---|---|---|
| Backend bauen | Das Backend einschließlich des neuen Request-Modells lässt sich kompilieren. | Erster Build: 0 Fehler und 0 Warnungen. Nach Ergänzung von `[Required]` und `[Range]` erneut durch Sarinas Terminalausgabe bestätigt: `dotnet build Freepark.sln --no-restore` erfolgreich in 1,4 Sekunden. Keine Aussage über das Laufzeitverhalten. |
| Backend mit Validator bauen | Das Backend einschließlich `ParkingReportValidator` lässt sich kompilieren. | Durch Sarinas Terminalausgabe bestätigt: `dotnet build Freepark.sln --no-restore` erfolgreich in 1,3 Sekunden nach Korrektur von `ValidationContext`. Verhaltenstests stehen noch aus. |
| Gültige Meldung senden | Installations-ID, technische Meldungs-ID und gültige Koordinaten werden angenommen. Erst nach erfolgreicher Speicherung folgt die Erfolgsantwort gemäß API-Vertrag. | Offen. |
| Gespeicherte Daten prüfen | Die Datenbank enthält die übermittelten IDs und Koordinaten sowie einen serverseitig gesetzten Zeitstempel. | Offen. |
| Pflichtfelder einzeln weglassen | Fehlende Installations-ID, Meldungs-ID oder Koordinaten führen jeweils zu einer Fehlerantwort ohne neuen Datenbankeintrag. | Offen. |
| Leere IDs senden | Leere oder ausschließlich aus Leerzeichen bestehende IDs werden ohne neuen Datenbankeintrag abgelehnt. | Offen. |
| Ungültige Koordinaten senden | Breitengrade außerhalb von −90 bis 90 und Längengrade außerhalb von −180 bis 180 werden ohne neuen Datenbankeintrag abgelehnt. | Offen. |
| Koordinatengrenzen und Null prüfen | Gültige Grenzwerte und der Zahlenwert `0` werden als vorhandene, gültige Koordinaten behandelt. | Offen. |
| Fehlerhaftes JSON oder falsche Datentypen senden | Die API liefert eine Fehlerantwort gemäß API-Vertrag und speichert keine Meldung. | Offen. |
| Speicherfehler auslösen | Bei fehlgeschlagener Speicherung wird keine Erfolgsantwort zurückgegeben. | Offen. |
| Persistenz nach Neustart prüfen | Eine erfolgreich gespeicherte Meldung bleibt nach dem Neustart des Backends in SQLite vorhanden. | Offen. |
| Ergebnis für spätere Radiusablehnung prüfen | Der API-Vertrag unterscheidet eine Ablehnung nach FA-11 von Erfolg und ungültigen Eingaben. Die eigentliche Radiusprüfung wird in Ticket10 getestet. | Offen. |
| Datenzugriff prüfen | Der fachliche Datenzugriff ist gekapselt. | Offen. |
| HTTPS-Konfiguration prüfen | Verschlüsselte Kommunikation ist vorgesehen; die Konfiguration enthält keine Geheimnisse im Repository. | Offen. |
