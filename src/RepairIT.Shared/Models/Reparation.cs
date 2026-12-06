using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

/// <summary>
/// Réparation déposée par un client. Le client, l'ordinateur et l'utilisateur appartiennent
/// à d'autres microservices : seuls leurs identifiants sont stockés (pas de clé étrangère).
/// </summary>
public class Reparation
{
    public int Id { get; set; }
    public DateTime DateDepot { get; set; }
    public DateTime? DateCloture { get; set; }
    public StatutReparation Statut { get; set; } = StatutReparation.EnAttente;
    public TypeReparation TypeReparation { get; set; }
    public decimal Montant { get; set; }
    public string? Description { get; set; }
    public bool EstArchivee { get; set; }
    public int ClientId { get; set; }
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }

    public bool EstCloturee => DateCloture.HasValue;
}
