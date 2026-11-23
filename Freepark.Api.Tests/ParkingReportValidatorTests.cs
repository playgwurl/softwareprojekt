using Freepark.Api.Models;
using Freepark.Api.Validation;
using Xunit;
using System.Text.Json;

/*
automatische Tests für den Validator
*/
public sealed class ParkingReportValidatorTests
{


    // Test 1 ----------------------------------------------------------------------------------------------------------
 
    [Fact]
    public void Valid_request_has_no_errors()
    {
        //neues Objekt erstellen und speichern:
        var request = new CreateParkingReportRequest
        {
            // Eigentschaften von dem neuen Objekt setzen:
            ReportId = Guid.NewGuid().ToString("D"),
            InstallationId = Guid.NewGuid().ToString("D"),
            Latitude = 52.1205,
            Longitude = 11.6276
        };
        // Bsp.anfrage wird an Validator geschickt und die zurückgegebene Fehler werden gespeichert:
        var errors = ParkingReportValidator.Validate(request);
        // Aussage prüfen: falls kein Fehler -> Test bestanden
        //                 sonst -> Test fehlgeschlagen
        Assert.Empty(errors);
    }



    // Test 2 ----------------------------------------------------------------------------------------------------------
 
    [Theory]    // eine Test kennzeichnen, der mit unterschiedlichen Eingaben ausgeführt wird
    // Daten für jeden durchlauf liefern:
    [InlineData("keine-uuid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Invalid_report_id_is_rejected(string reportId)
    {
        var request = new CreateParkingReportRequest
        {
            ReportId = reportId,
            InstallationId = Guid.NewGuid().ToString("D"),
            Latitude = 52.1205,
            Longitude = 11.6276
        };
        // Anfrage prüfen und Fehler sammeln:
        var errors = ParkingReportValidator.Validate(request);

        Assert.Contains(errors,
            error => error.MemberNames.Contains(nameof(request.ReportId)));
        
    }



    // Test 3 ----------------------------------------------------------------------------------------------------------

    [Fact]
    public void Json_fields_are_mapped_to_request_properties()
    {
        // JSON-Beispielanfrage:
        var json = """
        {
            "meldungId": "2c71a0a8-6826-4f63-a838-1edc529cb240",
            "installationId": "77acb559-8246-40a0-b796-6b848174d478",
            "breitengrad": 52.1205,
            "laengengrad": 11.6276
        }
        """;

        // JSON-Test in ein C#-Objekt umwandeln:
        var request = JsonSerializer.Deserialize<CreateParkingReportRequest>
        (
            json, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        );
        
        Assert.NotNull(request);    // Prüfen on Objekt vorhanden ist
        Assert.Equal("2c71a0a8-6826-4f63-a838-1edc529cb240", request.ReportId);
        Assert.Equal("77acb559-8246-40a0-b796-6b848174d478", request.InstallationId);
        Assert.Equal(52.1205, request.Latitude);
        Assert.Equal(11.6276, request.Longitude);
    }



    // Test 4 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("\"52.1205\"", "11.6276")]  // mit "\" ein Anführungszeichen in eine normale C#-String zufügen
    [InlineData("52.1205", "\"11.6276\"")]
    public void Coordinates_as_json_strings_are_rejected(string latitudeJson, string longitudeJson)
    {
        // Jeweils eine Koordinate wird als String übertragen:
        // "$$" damit wir Werte mit "{{}}" einsetzen können.
    var json = $$"""
        {
            "meldungId": "2c71a0a8-6826-4f63-a838-1edc529cb240",
            "installationId": "77acb559-8246-40a0-b796-6b848174d478",
            "breitengrad": {{latitudeJson}},
            "laengengrad": {{longitudeJson}}
        }
        """;

        // wird erwartet, dass die Umwandlung abgelehnt wird:
        Assert.Throws<JsonException>(
            () => JsonSerializer.Deserialize<CreateParkingReportRequest>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web))
        );
    }



    // Test 5 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("keine-uuid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Invalid_installation_id_is_rejected(string installationId)
    {
        var request = new CreateParkingReportRequest
        {
            ReportId = Guid.NewGuid().ToString("D"),
            InstallationId = installationId,
            Latitude = 52.1205,
            Longitude = 11.6276
        };

        var errors = ParkingReportValidator.Validate(request);

        Assert.Contains(errors,
            error => error.MemberNames.Contains(nameof(request.InstallationId)));
    }



    // Test 6 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(nameof(CreateParkingReportRequest.ReportId))]
    [InlineData(nameof(CreateParkingReportRequest.InstallationId))]
    [InlineData(nameof(CreateParkingReportRequest.Latitude))]
    [InlineData(nameof(CreateParkingReportRequest.Longitude))]
    public void Missing_required_field_is_rejected(string missingField)
    {
        // Alle Felder sind gültig, nur das ausgewählte Feld fehlt.
        var request = new CreateParkingReportRequest
        {
            ReportId = missingField == nameof(CreateParkingReportRequest.ReportId)
                ? null : Guid.NewGuid().ToString("D"),

            InstallationId = missingField == nameof(CreateParkingReportRequest.InstallationId)
                ? null : Guid.NewGuid().ToString("D"),

            Latitude = missingField == nameof(CreateParkingReportRequest.Latitude)
                ? null : 52.1205,

            Longitude = missingField == nameof(CreateParkingReportRequest.Longitude)
                ? null : 11.6276
        };

        var errors = ParkingReportValidator.Validate(request);

        Assert.Contains(errors,
            error => error.MemberNames.Contains(missingField));
    }



    // Test 7 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(-90.1, 11.6276, nameof(CreateParkingReportRequest.Latitude))]
    [InlineData(90.1, 11.6276, nameof(CreateParkingReportRequest.Latitude))]
    [InlineData(52.1205, -180.1, nameof(CreateParkingReportRequest.Longitude))]
    [InlineData(52.1205, 180.1, nameof(CreateParkingReportRequest.Longitude))]
    public void Out_of_range_coordinates_are_rejected(
        double latitude,
        double longitude,
        string invalidField)
    {
        var request = new CreateParkingReportRequest
        {
            ReportId = Guid.NewGuid().ToString("D"),
            InstallationId = Guid.NewGuid().ToString("D"),
            Latitude = latitude,
            Longitude = longitude
        };

        var errors = ParkingReportValidator.Validate(request);

        Assert.Contains(errors,
            error => error.MemberNames.Contains(invalidField));
    }



    // Test 8 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(-90.0, -180.0)]
    [InlineData(-90.0, 180.0)]
    [InlineData(90.0, -180.0)]
    [InlineData(90.0, 180.0)]
    [InlineData(0.0, 0.0)]
    public void Coordinate_boundaries_and_zero_are_valid(
        double latitude,
        double longitude)
    {
        var request = new CreateParkingReportRequest
        {
            ReportId = Guid.NewGuid().ToString("D"),
            InstallationId = Guid.NewGuid().ToString("D"),
            Latitude = latitude,
            Longitude = longitude
        };

        var errors = ParkingReportValidator.Validate(request);

        Assert.Empty(errors);
    }



    // Test 9 ----------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("", true)]
    [InlineData("   ", true)]
    public void Blank_ids_are_rejected(string id, bool useInstallationId)
    {
        var request = new CreateParkingReportRequest
        {
            ReportId = useInstallationId
                ? Guid.NewGuid().ToString("D") : id,

            InstallationId = useInstallationId
                ? id : Guid.NewGuid().ToString("D"),

            Latitude = 52.1205,
            Longitude = 11.6276
        };

        var invalidField = useInstallationId
            ? nameof(request.InstallationId)
            : nameof(request.ReportId);

        var errors = ParkingReportValidator.Validate(request);

        Assert.Contains(errors,
            error => error.MemberNames.Contains(invalidField));
    }
}