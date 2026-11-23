
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; // macht die [Attribute] in der Datei verfügbar

namespace Freepark.Api.Models;

/*
Beschreibt die Daten, die die App zum Anlegen einer Parkplatzmeldung sendet.
*/
public sealed class CreateParkingReportRequest : IValidatableObject
{
    // Kennzeichnet den einzelnen Meldevorgang:
    [Required]  // Meldung-ID darf nicht leer sein (Pflichtfeld)
    [JsonPropertyName("meldungId")]     // die Namen an den entsprechenden JSON-Felder ausdrücklich zuordnen
    public string? ReportId { get; init; }

    // Kennzeichnet die App-Installation ohne Benutzerkonto:
    [Required]
    [JsonPropertyName("installationId")]
    public string? InstallationId { get; init; }

    // Nullable erlaubt später, fehlende Koordinaten vom gültigen Wert 0 zu unterscheiden:
    [Required]
    [Range(-90.0, 90.0)]
    [JsonPropertyName("breitengrad")]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public double? Latitude { get; init; }

    [Required]
    [Range(-180.0, 180.0)]
    [JsonPropertyName("laengengrad")]
    [JsonNumberHandling(JsonNumberHandling.Strict)]
    public double? Longitude { get; init; }
    /*
    das '?' in den Methoden sorgt dafür, dass der Wert von einem nicht gesetzten Feld als
    "nicht vorhanden" erkannt wird. Standardmäßig hat ein leeres Feld den Wert '0', und das
    ist ein gültiger Wert.
    */



    /*
    Methode zu prüfen ob die beiden IDs, die von der App geschickt werden gültig sind.
    */
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // prüft Meldung-ID:
        if (!string.IsNullOrWhiteSpace(ReportId))
        {
            if (!Guid.TryParseExact(ReportId, "D", out var reportId) || reportId == Guid.Empty)
            {
                yield return new ValidationResult("MeldungID muss eine gültige UUID mit Bindestrichen sein."
                + "Darf nicht nur aus Nullen bestehen.", new[] {nameof(ReportId)});
            }
        }

        // prüft InstallationId:
        if (!string.IsNullOrWhiteSpace(InstallationId)) {
            if (!Guid.TryParseExact(InstallationId, "D", out var installationId) || installationId == Guid.Empty)
            {
                yield return new ValidationResult("InstallationID muss eine gültige UUID mit Bindestrichen sein."
                + "Darf nicht nur aus Nullen bestehen.", new[] {nameof(InstallationId)});
            }
        }
    }
}
