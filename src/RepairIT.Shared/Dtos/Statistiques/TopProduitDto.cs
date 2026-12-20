namespace RepairIT.Shared.Dtos.Statistiques;

/// <summary>Un produit du classement des ventes (rang 1 = le plus vendu en quantité).</summary>
public record TopProduitDto(
    int Rang,
    int OrdinateurId,
    string Marque,
    string Modele,
    int QuantiteVendue,
    decimal ChiffreAffaires);
