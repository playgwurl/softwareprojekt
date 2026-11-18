using System.Text.Json;

namespace Freepark.Api.Validation;

/*
Stadtgrenze von MD aus der GeoJSON-Datei "magdeburg_simplify0.geojson" einlesen
und die Koordinaten speichern.
Zusätzlich wird auch geprüft ob die Datei die erwartete Struktur enthält.
*/
 public sealed class CityBoundaryValidator
{
    // Die gespeicherte Grenze:
    private readonly List<(double Longitude, double Latitude)> boundary;

    // Beim erzeugen eines neues Objekts wird dieses Konstruktor ausgeführt:
    public CityBoundaryValidator(string filepath)
    {
        var json = File.ReadAllText(filepath);

        using var document = JsonDocument.Parse(json);  // JSON-Struktur ablesen

        // "features" lesen:
        var features = document.RootElement.GetProperty("features");
        if (features.GetArrayLength() != 1)
        {
            throw new InvalidOperationException("Die Grenzdatei muss genau ein Stadtgebiet enthalten.");
        }
        // Das erste Element holen:
        var feat = features[0];
        if (feat.GetProperty("properties").GetProperty("AGS").GetString() != "15003000")
        {
            throw new InvalidOperationException("Die Grenzdatie muss Magdeburg enthalten.");
        }

        // Prüfen ob die Grenze ein Polygon ist:
        var geo = feat.GetProperty("geometry");
        if (geo.GetProperty("type").GetString() != "Polygon")
        {
            throw new InvalidOperationException("Die Grenzdatie muss ein Polygon enthalten.");
        }

        // Löcher in dem Polygon ausschließen:
        var rings = geo.GetProperty("coordinates");
        if (rings.GetArrayLength() != 1)
        {
            throw new InvalidOperationException("Polygon mit genau einem Ring wird erwartet.");
        }

        // Koordinate der Grenze speichern:
        boundary = new List<(double longitude, double latitude)>();
        foreach (var coordinate in rings[0].EnumerateArray())
        {
            boundary.Add((coordinate[0].GetDouble(), coordinate[1].GetDouble()));
        }
        // Prüfen ob der Ring geschlossen ist:
        if (boundary.Count < 4 || boundary[0] != boundary[^1])
        {                                             // '^1' ist der letzte Eintrag (^ zählt vom Ende.)
            throw new InvalidOperationException("Der Grenzring muss geschlossen sein und mindestens vier Punkte enthalten.");
        }
    }


    /*
    Prüft, ob der Standort innerhalb der Stadtgrenze liegt.
    Punkte auf der Grenze werden ebenfalls akzeptiert.
    Dazu wird ein gedachter waagerechter Strahl nach rechts betrachtet:
    Eine ungerade Anzahl von Grenzüberquerungen -> innerhalb,
    eine gerade Anzahl -> außerhalb.
    */
    public bool IsInside(double latitude, double longitude)
    {
        if (!double.IsFinite(latitude) || !double.IsFinite(longitude)
        || latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
        {
            return false;
        }

        var inside = false;

        for (var i = 0; i < boundary.Count -1; i++)
        {
            var start = boundary[i];
            var end = boundary[i + 1];

            // Punkte auf der Grenze gelten als innerhalb:
            if (IsOnSegment(longitude, latitude, start, end))
            {
                return true;
            }

            // Nur Kanten betrachten, die die Höhe des Standorts kreuzen.
            if ((start.Latitude > latitude) != (end.Latitude > latitude))
            {
                var intersectionLongitude = start.Longitude
                                            + (latitude - start.Latitude)
                                            * (end.Longitude - start.Longitude)
                                            / (end.Latitude - start.Latitude);

                if (longitude < intersectionLongitude)
                {
                    inside = !inside;
                }
            }
        }

        return inside;
    }


    /*
    Prüft, ob der Standort auf einer einzelnen Grenzkante liegt.
    Dazu wird der nächstgelegene Punkt auf der Kante berechnet
    und sein Abstand zum Standort mit einer kleinen Toleranz verglichen.
    */
    private static bool IsOnSegment(double longitude, double latitude, (double Longitude, double Latitude) start, (double Longitude, double Latitude) end)
    {
        var dx = end.Longitude - start.Longitude;
        var dy = end.Latitude - start.Latitude;
        var lengthSquared = dx * dx + dy * dy;

        // kleine numerische Toleranz in Grad, kein fachlicher Sperrradius:
        const double tolerance = 1e-10;
        
        double t;
        if (lengthSquared == 0)
        {
            t = 0;
        }
        else
        {
            // Mit 'Math.Clamp(...)' das Ergebnis auf Bereich von 0 bis 1 begrenzen:
            t = Math.Clamp(((longitude - start.Longitude) * dx
                            + (latitude - start.Latitude) * dy) / lengthSquared,
                            0, 1);
        }

        var nearestLongitude = start.Longitude + t * dx;
        var nearestLatitude = start.Latitude + t * dy;

        var distanceX = longitude - nearestLongitude;
        var distanceY = latitude - nearestLatitude;

        if (distanceX * distanceX + distanceY * distanceY <= tolerance * tolerance)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}