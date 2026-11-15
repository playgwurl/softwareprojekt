namespace Freepark.Api.Models;

// Repräsentiert eine einzelne Meldung einer freien Parkmöglichkeit.
public sealed record Meldung(
    Guid MeldungId, // ID der Meldung
    Guid InstallationId, // ID der Installation, die die Meldung erstellt hat
    double Breitengrad, // Geografische Breite
    double Laengengrad, // Geografische Länge
    DateTime Zeitstempel); // Zeitstempel der Meldung
