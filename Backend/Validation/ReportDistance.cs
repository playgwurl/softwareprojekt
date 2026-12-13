namespace Freepark.Api.Validation;

public static class ReportDistance
{
    public static double InMeters(
        double latitudeA, double longitudeA,
        double latitudeB, double longitudeB)
    {
        // Haversine-Formel: https://de.wikipedia.org/wiki/Haversine-Formel
        const double earthRadiusMeters = 6_371_000; // approximierter mittlerer Erdradius in Metern
        const double radiansPerDegree = Math.PI / 180;  // Umrechnung von Grad in Bogenmaß. Sin und Cos erwarten Bogenmaß. 

        var latitudeDelta = (latitudeB - latitudeA) * radiansPerDegree; // gibt an wie weit punkt B nördlich oder südlich von Punkt A liegt. (in Bogenmaß)
        var longitudeDelta = (longitudeB - longitudeA) * radiansPerDegree; // gibt an wie weit punkt B östlich oder westlich von Punkt A liegt. (in Bogenmaß)
        var sinHalfLatitude = Math.Sin(latitudeDelta / 2); // Sinus des halben Breitengradunterschieds
        var sinHalfLongitude = Math.Sin(longitudeDelta / 2); // Sinus des halben Längengradunterschieds
        // Zusammenfassung der Haversine-Formel. Berechnung der Entfernung zwischen zwei Punkten auf einer Kugeloberfläche.
        var haversine 
        = sinHalfLatitude 
            * sinHalfLatitude 
                + Math.Cos(latitudeA * radiansPerDegree) 
                    * Math.Cos(latitudeB * radiansPerDegree)
                        * sinHalfLongitude 
                            * sinHalfLongitude;

        // Berechnung der Entfernung in Metern zwischen den beiden Punkten auf der Erdoberfläche.
        return 2 * earthRadiusMeters
            // Math.Clamp Begrenzt Rundungsabweichungen, damit der Arkussinus einen gültigen Eingabewert erhält.
            * Math.Asin(Math.Sqrt(Math.Clamp(haversine, 0, 1))); 

    }
}