using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos.Reparations;

/// <summary>Montant définitif facturé au client lors de la clôture.</summary>
/// <remarks>Sur un record, l'attribut de validation se place sur le paramètre du constructeur (exigé par ASP.NET Core).</remarks>
public record ClotureReparationDto(
    [Range(0, 100000, ErrorMessage = "Le montant doit être positif.")] decimal MontantFinal);
