using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

/// <summary>Types d'intervention proposés par l'atelier.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TypeReparation
{
    Diagnostic,
    ReinstallationWindows,
    NettoyageComplet,
    ChangementEcran,
    ChangementSsd,
    ChangementRam,
    ChangementBatterie,
    SuppressionVirus,
    RecuperationDonnees
}
