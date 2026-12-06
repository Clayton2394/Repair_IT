using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos.Reparations;

/// <summary>Données saisies pour enregistrer une nouvelle réparation.</summary>
public class ReparationSaisieDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'utilisateur qui enregistre la réparation est obligatoire.")]
    public int UtilisateurId { get; set; }

    public TypeReparation TypeReparation { get; set; } = TypeReparation.Diagnostic;

    /// <summary>Montant estimé au dépôt ; le montant définitif est fixé à la clôture.</summary>
    [Range(0, 100000, ErrorMessage = "Le montant doit être positif.")]
    public decimal MontantEstime { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
