
using System.ComponentModel.DataAnnotations; // macht die [Attribute] in der Datei verfügbar

namespace Freepark.Api.Models;

/*
Beschreibt die Daten, die die App zum Anlegen einer Parkplatzmeldung sendet.
*/
public sealed class CreateParkingReportRequest
{
    // Kennzeichnet den einzelnen Meldevorgang:
    [Required]  // Meldung-ID darf nicht leer sein (Pflichtfeld)
    public string? ReportId { get; init; }

    // Kennzeichnet die App-Installation ohne Benutzerkonto:
    [Required]
    public string? InstallationId { get; init; }

    // Nullable erlaubt später, fehlende Koordinaten vom gültigen Wert 0 zu unterscheiden:
    [Required]
    [Range(-90.0, 90.0)]
    public double? Latitude { get; init; }

    [Required]
    [Range(-180.0, 180.0)]
    public double? Longitude { get; init; }
}
/*
das '?' in den Methoden sorgt dafür, dass der Wert von einem nicht gesetzten Feld als
"nicht vorhanden" erkannt wird. Standardmäßig hat ein leeres Feld den Wert '0', und das
ist ein gültiger Wert.
*/
