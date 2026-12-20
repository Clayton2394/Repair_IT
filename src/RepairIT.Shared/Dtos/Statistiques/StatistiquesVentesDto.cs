namespace RepairIT.Shared.Dtos.Statistiques;

/// <summary>Indicateurs généraux du tableau de bord des ventes.</summary>
/// <param name="EvolutionMensuellePourcentage">
/// Évolution du mois en cours par rapport au mois précédent, en % (null si le mois précédent est à 0).
/// </param>
public record StatistiquesVentesDto(
    int NombreVentes,
    int NombreUnitesVendues,
    decimal ChiffreAffairesTotal,
    decimal PanierMoyen,
    decimal ChiffreAffairesMoisEnCours,
    decimal ChiffreAffairesMoisPrecedent,
    decimal? EvolutionMensuellePourcentage,
    MeilleurVendeurDto? MeilleurVendeur,
    TopProduitDto? ProduitLePlusVendu);

/// <summary>Vendeur ayant réalisé le plus gros chiffre d'affaires.</summary>
public record MeilleurVendeurDto(int UtilisateurId, int NombreVentes, decimal ChiffreAffaires);
