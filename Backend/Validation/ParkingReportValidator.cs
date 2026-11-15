using System.ComponentModel.DataAnnotations;
using Freepark.Api.Models;

// 'namespace' is to group related code identifiers
namespace Freepark.Api.Validation;

/*
Führt die Prüfregeln einer eingehenden Meldung aus. Gefundene Fehler werden
gesammelt. Legt fest, welches Objekt geprüft werden soll. Am Ende werden alle
Attribute geprüft, darunter 'REquired' und 'Range'
*/
public static class ParkingReportValidator
{
    public static List<ValidationResult> Validate(CreateParkingReportRequest request)
    {
        var errors = new List<ValidationResult>();

        var context = new ValidationContext(request);

        Validator.TryValidateObject(request, context, errors, validateAllProperties: true);

        return errors;
    }
}