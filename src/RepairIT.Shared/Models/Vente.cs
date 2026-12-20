namespace RepairIT.Shared.Models;

/// <summary>
/// Vente d'un ou plusieurs exemplaires d'un ordinateur à un client. Le client, l'ordinateur et le vendeur
/// appartiennent à d'autres microservices : seuls leurs identifiants sont stockés (pas de clé étrangère).
/// La marque et le modèle sont recopiés au moment de la vente, pour que l'historique et le top des
/// produits restent justes même si l'ordinateur est modifié ou supprimé du catalogue ensuite.
/// </summary>
public class Vente
{
    public int Id { get; set; }
    public DateTime DateVente { get; set; }
    public int ClientId { get; set; }
    public int UtilisateurId { get; set; }
    public int OrdinateurId { get; set; }
    public string Marque { get; set; } = string.Empty;
    public string Modele { get; set; } = string.Empty;
    public int Quantite { get; set; } = 1;
    public decimal PrixUnitaire { get; set; }

    /// <summary>Montant total de la vente : quantité × prix unitaire.</summary>
    public decimal Montant { get; set; }
}
