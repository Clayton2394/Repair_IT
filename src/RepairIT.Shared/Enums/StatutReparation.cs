using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

/// <summary>Étapes du cycle de vie d'une réparation.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatutReparation
{
    EnAttente,
    Diagnostic,
    EnCours,
    Termine,
    Livre,
    Annule
}
