using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos.Ventes;

/// <summary>
/// Données saisies pour enregistrer une vente. La date et le montant sont calculés par le service.
/// La marque, le modèle et le prix sont ceux de l'ordinateur du catalogue au moment de la vente.
/// </summary>
public class VenteSaisieDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Le vendeur est obligatoire.")]
    public int UtilisateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }

    [Required(ErrorMessage = "La marque est obligatoire.")]
    [StringLength(50)]
    public string Marque { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le modèle est obligatoire.")]
    [StringLength(100)]
    public string Modele { get; set; } = string.Empty;

    [Range(1, 1000, ErrorMessage = "La quantité doit être comprise entre 1 et 1000.")]
    public int Quantite { get; set; } = 1;

    [Range(0.01, 100000, ErrorMessage = "Le prix unitaire doit être compris entre 0,01 et 100 000 €.")]
    public decimal PrixUnitaire { get; set; }
}
