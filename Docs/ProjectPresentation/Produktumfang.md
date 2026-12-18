# Produktumfang

## Was kann man mit Freepark machen?

Mit Freepark können Nutzer nun Hinweise auf kostenlose Parkmöglichkeiten in
Magdeburg melden und die Meldungen anderer auf einer Karte ansehen.

Die Karte wächst durch Crowdwork. Wer vor Ort eine Parkmöglichkeit entdeckt,
kann den Hinweis mit der Community teilen. Davon profitieren auch Nutzer,
die selbst keine Meldung abgeben.

Beim Herauszoomen fasst die App nahe Meldungen zu Hotspots zusammen und zeigt,
wie viele Meldungen dort vorliegen. Die Hotspots helfen bei der Orientierung.
Ob ein Stellplatz gerade frei ist und welche Parkregeln dort gelten, müssen
Nutzer vor Ort prüfen.

## Welche Teile sind im MVP umgesetzt?

- **Karte ansehen.**  
Die Android-App zeigt gemeinschaftliche Meldungen in Magdeburg als einzelne Punkte oder zusammengefasst als Hotspots mit Meldungsanzahl.
- **Parkmöglichkeit melden.**  
Nach dem Tippen auf den Meldebutton erfasst die App einmalig den aktuellen Standort. Das Backend prüft die Meldung, speichert gültige Einträge zentral und stellt sie anderen Nutzern bereit.
- **Rückmeldung erhalten und erneut senden.**  
Die App meldet Erfolg oder Fehler. Eine offene Meldung kann erneut gesendet werden, ohne einen zweiten Eintrag zu erzeugen.
- **Wiederholte Meldungen begrenzen.**  
Neue Meldungen derselben App-Installation werden abgelehnt, wenn von ihr bereits ein Punkt im Sperrradius liegt. Der aktuelle Erprobungswert beträgt 30 m.

## Wie steht es einem zur Verfügung und wie startet man Freepark?

Freepark steht als Quellcode im Projekt-Repository bereit. Das Projekt
enthält die Android-App und das Backend. Die SQLite-Datenbank für die
Meldungen wird beim Start automatisch angelegt.

Für den lokalen Start braucht man .NET SDK 8 und Android Studio mit
Android SDK und Emulator.

1. Im Hauptordner des Repositorys das Backend starten:
   `dotnet run --project Backend/Freepark.Api.csproj --launch-profile http`
2. Den Ordner `Android-App` in Android Studio öffnen und das Modul `app`
   auf einem Emulator starten. Backend und Emulator laufen auf demselben Rechner.
3. Um eine Meldung auszuprobieren, im Emulator einen Standort in Magdeburg
   setzen, auf den Meldebutton tippen und den genauen Standort erlauben.

## Welche Teile fehlen noch oder sind geplant?

- **Meldepunkte öffnen und bewerten.**  
Nutzer könnten einen Punkt antippen,
  sein Alter sehen und rückmelden, ob der Hinweis noch aktuell ist.
- **Strafzettel melden.**  
Wer an einer Stelle einen Strafzettel erhalten hat,
  könnte Ort, Zeitpunkt und Grund als Hinweis für andere hinterlegen.
- **Gefahrenstellen und Einschränkungen melden.**  
Nutzer könnten Baustellen,
  vorübergehende Halteverbote oder schlecht einsehbare Stellen markieren und
  die Hinweise bei Bedarf zeitlich begrenzen.
- **Safe Zones und Danger Zones anzeigen.**  
Blaue Zonen könnten Bereiche mit
  mehreren aktuell bestätigten Parkhinweisen markieren. Rote Zonen könnten
  gemeldete Einschränkungen oder Gefahrenstellen hervorheben. Ein Strafzettel
  kann einen konkreten Vorfall an einer Adresse belegen. Mehrere aktuelle
  Strafzettelmeldungen am selben Straßenabschnitt können eine Warnzone
  stützen. Maßgeblich bleiben die Regeln vor Ort.
- **Karte übersichtlicher gestalten.**  
Eindeutige Symbole, eine Legende, Filter
  und eine Detailansicht könnten Parkhinweise und Warnungen unterscheidbar
  machen. Die Bedeutung der Zonen wäre dadurch auch ohne Farbe erkennbar.
