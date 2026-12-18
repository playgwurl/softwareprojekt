# Objektorientierte Analyse als Grundlage der Klassendiagramme
## Fachliche Begriffe und Regeln (OOA)

| Begriff | Definition |
|---|---|
| Meldung | Ein einzelner gemeldeter Meldepunkt. Für ihn sind Meldungs-ID, Installations-ID, Breitengrad, Längengrad und ein vom Backend ergänzter Zeitstempel vorgesehen. Gültige Meldungen bleiben zentral gespeichert und sind gemeinschaftlich abrufbar/einsehbar. |
| Installations-ID | Dauerhaft lokal gespeicherte Kennung einer App-Installation. Sie dient der Begrenzung wiederholter Meldungen; es gibt kein Benutzerprofil. |
| Hotspot | Darstellung einer Häufung räumlich naher Meldungen. Die einzelnen Meldungen bleiben als eigene Objekte auffindbar. Ein Hotspot behauptet weder freie Stellplätze noch eine geprüfte Parkberechtigung. |

**Zwei Radiusregeln sind auseinanderzuhalten:** FA-11 begrenzt neue Meldepunkte *derselben Installation*. FA-09 gruppiert räumlich nahe Meldungen *aller Installationen* zur Hotspot-Darstellung. Der Sperrradius ist entwicklerseitig konfigurierbar (aktuell 30 m als Erprobungswert). Die Hotspot-Darstellung nutzt derzeit 50 Bildschirmpixel bis Cluster-Zoomstufe 14; ihr geografischer Umfang hängt vom Zoom ab. Beide Werte beschreiben unterschiedliche Regeln. Eine bloße Überschneidung zweier Kreise führt nach FA-11 nicht zur Ablehnung; entscheidend ist der Abstand der Meldepunkte.

## Anpassbare Sperrregel

Der Sperrradius R ist eine zentral konfigurierbare positive ganze Zahl in Metern (`Reporting:RepeatRadiusMeters` in `Backend/appsettings.json`). 30 m sind der aktuelle Erprobungswert, kein dauerhaft festgelegter Optimalwert. Entwickler können R anhand von Nutzungserfahrungen anpassen, um nützliche gemeinschaftliche Meldungen zu ermöglichen und räumliche Mehrfachmeldungen derselben Installation zu begrenzen. Änderungen gelten nach Backend-Neustart für neue Meldevorgänge; vorhandene Meldungen bleiben erhalten. Eine automatische Anpassung oder Einstellung durch App-Nutzer ist nicht implementiert. Die Regel erschwert wiederholte Meldungen, garantiert aber keinen vollständigen Missbrauchsschutz.
