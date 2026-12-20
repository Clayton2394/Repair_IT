using RepairIT.Shared.Dtos.Statistiques;

namespace RepairIT.SalesService.Services;

/// <summary>Tableau de bord des ventes : chiffre d'affaires, top des produits vendus, statistiques et exports.</summary>
public interface IStatistiquesService
{
    /// <summary>Chiffre d'affaires total et par mois, sur une période facultative (bornes incluses).</summary>
    Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync(DateOnly? debut = null, DateOnly? fin = null);

    /// <summary>Les produits les plus vendus en quantité (à égalité : le plus gros chiffre d'affaires d'abord).</summary>
    Task<IReadOnlyList<TopProduitDto>> ObtenirTopProduitsAsync(int nombre);

    /// <summary>Indicateurs généraux : volumes, panier moyen, mois en cours, meilleur vendeur…</summary>
    Task<StatistiquesVentesDto> ObtenirStatistiquesAsync();

    Task<string> ExporterChiffreAffairesCsvAsync(DateOnly? debut = null, DateOnly? fin = null);
    Task<string> ExporterTopProduitsCsvAsync(int nombre);
}
