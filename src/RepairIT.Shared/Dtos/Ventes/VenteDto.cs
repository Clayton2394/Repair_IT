namespace RepairIT.Shared.Dtos.Ventes;

/// <summary>Représentation d'une vente renvoyée par l'API ventes.</summary>
public record VenteDto(
    int Id,
    DateTime DateVente,
    int ClientId,
    int UtilisateurId,
    int OrdinateurId,
    string Marque,
    string Modele,
    int Quantite,
    decimal PrixUnitaire,
    decimal Montant);
