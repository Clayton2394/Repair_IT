using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos.Clients;

/// <summary>Données saisies pour ajouter ou modifier un client.</summary>
public class ClientSaisieDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [RegularExpression(@"^\+?[0-9 .\-]{10,20}$", ErrorMessage = "Le téléphone n'est pas valide.")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse postale est obligatoire.")]
    [StringLength(200)]
    public string AdressePostale { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
}
