using RepairIT.SalesService.Repositories;
using RepairIT.Shared.Dtos.Statistiques;
using RepairIT.Shared.Export;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

/// <summary>
/// Calcule les indicateurs du tableau de bord à partir de l'historique des ventes.
/// Les ventes sont chargées une fois (async), puis toutes les agrégations sont faites en LINQ.
/// </summary>
public class StatistiquesService(
    IVenteRepository repository,
    TimeProvider horloge,
    ILogger<StatistiquesService> logger) : IStatistiquesService
{
    private static readonly IReadOnlyList<CsvColonne<ChiffreAffairesMensuelDto>> ColonnesChiffreAffaires =
    [
        new("Année", m => m.Annee),
        new("Mois", m => m.Mois),
        new("Nombre de ventes", m => m.NombreVentes),
        new("Chiffre d'affaires (€)", m => m.Montant)
    ];

    private static readonly IReadOnlyList<CsvColonne<TopProduitDto>> ColonnesTopProduits =
    [
        new("Rang", p => p.Rang),
        new("Ordinateur", p => p.OrdinateurId),
        new("Marque", p => p.Marque),
        new("Modèle", p => p.Modele),
        new("Quantité vendue", p => p.QuantiteVendue),
        new("Chiffre d'affaires (€)", p => p.ChiffreAffaires)
    ];

    public async Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync(DateOnly? debut = null, DateOnly? fin = null)
    {
        var ventes = SurPeriode(await repository.ListerAsync(), debut, fin).ToList();

        var parMois = ventes
            .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
            .OrderBy(groupe => groupe.Key.Year)
            .ThenBy(groupe => groupe.Key.Month)
            .Select(groupe => new ChiffreAffairesMensuelDto(
                groupe.Key.Year, groupe.Key.Month, groupe.Sum(v => v.Montant), groupe.Count()))
            .ToList();

        logger.LogInformation("Chiffre d'affaires calculé du {Debut} au {Fin} : {Nombre} ventes.",
            debut?.ToString() ?? "début", fin?.ToString() ?? "aujourd'hui", ventes.Count);

        return new ChiffreAffairesDto(debut, fin, ventes.Sum(v => v.Montant), ventes.Count, parMois);
    }

    public async Task<IReadOnlyList<TopProduitDto>> ObtenirTopProduitsAsync(int nombre)
    {
        var ventes = await repository.ListerAsync();
        logger.LogInformation("Calcul du top {Nombre} des produits vendus.", nombre);
        return ClasserProduits(ventes).Take(nombre).ToList();
    }

    public async Task<StatistiquesVentesDto> ObtenirStatistiquesAsync()
    {
        var ventes = await repository.ListerAsync();
        var debutMoisEnCours = PremierJourDuMois(horloge.GetUtcNow().UtcDateTime);
        var debutMoisPrecedent = debutMoisEnCours.AddMonths(-1);

        var chiffreAffairesTotal = ventes.Sum(v => v.Montant);
        var moisEnCours = ventes.Where(v => v.DateVente >= debutMoisEnCours).Sum(v => v.Montant);
        var moisPrecedent = ventes
            .Where(v => v.DateVente >= debutMoisPrecedent && v.DateVente < debutMoisEnCours)
            .Sum(v => v.Montant);

        logger.LogInformation("Statistiques des ventes calculées sur {Nombre} ventes.", ventes.Count);

        return new StatistiquesVentesDto(
            NombreVentes: ventes.Count,
            NombreUnitesVendues: ventes.Sum(v => v.Quantite),
            ChiffreAffairesTotal: chiffreAffairesTotal,
            PanierMoyen: ventes.Count == 0 ? 0 : Math.Round(chiffreAffairesTotal / ventes.Count, 2),
            ChiffreAffairesMoisEnCours: moisEnCours,
            ChiffreAffairesMoisPrecedent: moisPrecedent,
            EvolutionMensuellePourcentage: CalculerEvolution(moisPrecedent, moisEnCours),
            MeilleurVendeur: TrouverMeilleurVendeur(ventes),
            ProduitLePlusVendu: ClasserProduits(ventes).FirstOrDefault());
    }

    public async Task<string> ExporterChiffreAffairesCsvAsync(DateOnly? debut = null, DateOnly? fin = null)
    {
        var chiffreAffaires = await CalculerChiffreAffairesAsync(debut, fin);
        return CsvExporter.Exporter(chiffreAffaires.ParMois, ColonnesChiffreAffaires);
    }

    public async Task<string> ExporterTopProduitsCsvAsync(int nombre)
    {
        var topProduits = await ObtenirTopProduitsAsync(nombre);
        return CsvExporter.Exporter(topProduits, ColonnesTopProduits);
    }

    private static IEnumerable<Vente> SurPeriode(IEnumerable<Vente> ventes, DateOnly? debut, DateOnly? fin) =>
        ventes
            .Where(v => debut is null || DateOnly.FromDateTime(v.DateVente) >= debut)
            .Where(v => fin is null || DateOnly.FromDateTime(v.DateVente) <= fin);

    /// <summary>
    /// Regroupe les ventes par ordinateur et les classe : quantité vendue décroissante,
    /// puis chiffre d'affaires décroissant en cas d'égalité.
    /// </summary>
    private static IEnumerable<TopProduitDto> ClasserProduits(IEnumerable<Vente> ventes) =>
        ventes
            .GroupBy(v => v.OrdinateurId)
            .Select(groupe => new
            {
                OrdinateurId = groupe.Key,
                // Libellé enregistré lors de la vente la plus récente de ce produit
                Produit = groupe.OrderByDescending(v => v.DateVente).First(),
                Quantite = groupe.Sum(v => v.Quantite),
                ChiffreAffaires = groupe.Sum(v => v.Montant)
            })
            .OrderByDescending(p => p.Quantite)
            .ThenByDescending(p => p.ChiffreAffaires)
            .Select((p, index) => new TopProduitDto(
                index + 1, p.OrdinateurId, p.Produit.Marque, p.Produit.Modele, p.Quantite, p.ChiffreAffaires));

    private static MeilleurVendeurDto? TrouverMeilleurVendeur(IEnumerable<Vente> ventes) =>
        ventes
            .GroupBy(v => v.UtilisateurId)
            .Select(groupe => new MeilleurVendeurDto(groupe.Key, groupe.Count(), groupe.Sum(v => v.Montant)))
            .OrderByDescending(vendeur => vendeur.ChiffreAffaires)
            .FirstOrDefault();

    private static decimal? CalculerEvolution(decimal moisPrecedent, decimal moisEnCours) =>
        moisPrecedent == 0 ? null : Math.Round((moisEnCours - moisPrecedent) / moisPrecedent * 100, 1);

    private static DateTime PremierJourDuMois(DateTime date) => new(date.Year, date.Month, 1, 0, 0, 0, date.Kind);
}
