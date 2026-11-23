using Freepark.Api.Validation;
using Xunit;

public sealed class CityBoundaryValidatorTests
{
    [Theory]
    [InlineData(15, 15, true)]  // Innerhalb
    [InlineData(15, 25, false)] // Außerhalb
    [InlineData(10, 15, true)]  // Auf unterer Kante
    [InlineData(20, 15, true)]  // Auf oberer Kante
    [InlineData(15, 10, true)]  // Auf linker Kante
    [InlineData(15, 20, true)]  // Auf rechter Kante
    [InlineData(10, 10, true)]  // Auf einem Eckpunkt
    public void Point_is_classified_correctly(double latitude, double longitude, bool expected)
    {
        // Künstliche Grenze für einen unabhängig prüfbaren Test.
        var json = """
            {
                "type": "FeatureCollection",
                "features": [
                    {
                        "type": "Feature",
                        "properties": { "AGS": "15003000" },
                        "geometry": {
                            "type": "Polygon", "coordinates": [
                                [[10, 10], [20, 10], [20, 20], [10, 20],[10, 10]]
                            ]
                        }
                    }
                ]
            }
            """;
        // Pfad erstellen:
        var filePath = Path.Combine(Path.GetTempPath(), $"freepark-boundary-{Guid.NewGuid():N}.geojson");

        // Die Datei wieder aufräumen
        try
        {
            // Jetzt Datei erstellen und JSON-Test hineinschreiben:
            File.WriteAllText(filePath, json);
            // Validator erzeugen:
            var validator = new CityBoundaryValidator(filePath);
            var result = validator.IsInside(latitude, longitude);
            // Erwartung und Ergebnis vergleichen:
            Assert.Equal(expected, result);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Theory]
    [InlineData(52.1205, 11.6276, true)] // Innerhalb Magdeburgs
    [InlineData(52.5200, 13.4050, false)] // Berlin, außerhalb
    public void Magdeburg_boundary_classifies_locations_correctly(
        double latitude,
        double longitude,
        bool expected)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "magdeburg_simplify0.geojson");

        var validator = new CityBoundaryValidator(filePath);

        var result = validator.IsInside(latitude, longitude);

        Assert.Equal(expected, result);
    }
}