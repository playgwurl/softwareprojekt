# Risikoanalyse – Rückblick

## 1. Ungenaue Standorterfassung

- **Vorbeugung** – Die App verlangt für eine neue Meldung die genaue Standortberechtigung und erfasst die Position einmalig. Sie akzeptiert gültige Koordinaten mit einer angegebenen Ungenauigkeit von höchstens 50 m und einem Alter von höchstens 30 Sekunden. Bei ungeeigneten Werten zeigt sie eine Rückmeldung an.
- **Beobachtung und Reaktion** – Der Emulator lieferte nach einer Positionsänderung zunächst den vorherigen GPS-Fix. Das konnte die Radiusprüfung verfälschen. Mit einem GPS-Testanbieter haben wir den verwendeten Standort kontrolliert und die betroffenen Fälle erneut geprüft.
- **Offen** – Ungenaue Positionen in dicht bebauten Straßen bleiben möglich. Die vollständige Prüfung der Genauigkeits- und Altersgrenzen ist noch offen.

[Ticket 07](../../Tickets/Ticket07_Standort_und_Meldebutton.md) · [CurrentLocationProvider.kt](../../../Android-App/app/src/main/java/com/example/freeparkmd/Location/CurrentLocationProvider.kt#L182) · [Ticket07_Tests.md](../../TicketDocumentary/Ticket07_Tests.md#L25) · [Ticket10_Protokoll.md](../../TicketDocumentary/Ticket10_Protokoll.md#L31)

## 2. Falsche oder veraltete Parkplatzmeldungen

- **Vorbeugung** – Das Backend prüft Koordinaten und Stadtgrenze und speichert den Meldezeitpunkt. Ein Hinweis in der Kartenansicht erklärt die Grenzen der Meldungen.
- **Beobachtung** – Ein konkreter Vorfall mit einer falschen oder veralteten Meldung ist in den verlinkten Tests nicht dokumentiert. Die Prüfung deckt technisch ungültige Meldungen ab.
- **Offen** – Die Parkregeln vor Ort und die Aktualität der Meldung bleiben ungeprüft. Der Meldezeitpunkt könnte in der App angezeigt werden, damit Nutzer das Alter der Meldung einschätzen können.

[Ticket 05](../../Tickets/Ticket05_API_Meldung_anlegen.md) · [Ticket 11](../../Tickets/Ticket11_Hotspots.md) · [Program.cs](../../../Backend/Program.cs#L118) · [MeldungRepository.cs](../../../Backend/Storage/MeldungRepository.cs#L67) · [MapScreen.kt](../../../Android-App/app/src/main/java/com/example/freeparkmd/ui/theme/MapScreen.kt#L373) · [Ticket11_Tests.md](../../TicketDocumentary/Ticket11_Tests.md#L21)

## 3. Ungeeigneter Radius für Wiederholungsmeldungen

- **Vorbeugung** – Das Backend lehnt neue Meldungen derselben Installation bis einschließlich des eingestellten Sperrradius ab. Der Erprobungswert beträgt 30 m und lässt sich in der Backend-Konfiguration ändern. Der neue Wert gilt nach einem Backend-Neustart. Radiusprüfung und Speicherung laufen in derselben SQLite-Transaktion.
- **Beobachtung und Prüfung** – Die Emulator- und API-Tests bestätigten die Ablehnung innerhalb und genau auf der Grenze sowie die Annahme außerhalb. Bei 25 m Abstand führte die Einstellung 30 m zur Ablehnung und 20 m zur Annahme. Bei zwölf Tests mit parallelen Meldungen wurde jeweils nur eine gespeichert.
- **Offen** – Ob der Radius getrennte Parkmöglichkeiten in der Praxis zuverlässig unterscheidet, bleibt zu erproben.

[Ticket 10](../../Tickets/Ticket10_Wiederholte_Meldungen_begrenzen.md) · [appsettings.json](../../../Backend/appsettings.json#L12) · [MeldungRepository.cs](../../../Backend/Storage/MeldungRepository.cs#L28) · [Ticket10_Protokoll.md](../../TicketDocumentary/Ticket10_Protokoll.md#L34)

## 4. Probleme im Zusammenspiel von App und Backend fallen spät auf

- **Vorbeugung** – Wir haben die Melde-Schnittstelle dokumentiert und den Ablauf vom Senden bis zum Abruf und zur Anzeige auf zwei Emulatoren geprüft.
- **Beobachtung und Reaktion** – Eine identische Wiederholung lieferte zunächst HTTP 500, obwohl die Meldung gespeichert war. Die App sendet offene Meldungen mit denselben Daten erneut. Das Backend bestätigt eine bereits identisch gespeicherte Meldung mit HTTP 200 und lehnt abweichende Daten unter derselben ID als Konflikt ab. Beim simulierten Verlust der Erfolgsantwort zeigte die App nach dem erneuten Senden Erfolg. Es blieb bei einem Datensatz.
- **Weiterer Integrationsbefund** – Eine fehlende Schriftressource führte zu HTTP 404 und unsichtbaren Clusterzahlen. Mit „Noto Sans Regular“ erschien die Beschriftung.

[Ticket 02](../../Tickets/Ticket02_Anforderungen_und_Schnittstellen.md) · [Ticket 09](../../Tickets/Ticket09_Doppelte_Uebertragungen.md) · [Ticket 12](../../Tickets/Ticket12_Gesamtablauf_integrieren.md) · [Ticket02_Schnittstellen.md](../../TicketDocumentary/Ticket02_Schnittstellen.md)

[MapScreen.kt – erneutes Senden](../../../Android-App/app/src/main/java/com/example/freeparkmd/ui/theme/MapScreen.kt#L124) · [PendingReportStore.kt](../../../Android-App/app/src/main/java/com/example/freeparkmd/Location/PendingReportStore.kt#L14) · [Program.cs](../../../Backend/Program.cs#L201) · [Ticket12_Tests.md](../../TicketDocumentary/Ticket12_Tests.md)

[Ticket 11](../../Tickets/Ticket11_Hotspots.md) · [MapScreen.kt – Clusterschrift](../../../Android-App/app/src/main/java/com/example/freeparkmd/ui/theme/MapScreen.kt#L285) · [Ticket11_Tests.md](../../TicketDocumentary/Ticket11_Tests.md#L25)
