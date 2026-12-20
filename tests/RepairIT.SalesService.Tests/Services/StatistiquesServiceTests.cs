using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Models;
using static RepairIT.SalesService.Tests.VenteFabrique;

namespace RepairIT.SalesService.Tests.Services;

public class StatistiquesServiceTests
{
    private readonly Mock<IVenteRepository> repository = new();
    private readonly StatistiquesService service;

    /// <summary>
    /// Jeu de ventes de référence (date fixe des tests : 15/12/2026) :
    /// déc. = 1 399 + 1 098 = 2 497 € ; nov. = 1 399 + 897 = 2 296 € ; oct. = 1 499 € ; total = 6 292 €.
    /// </summary>
    private static readonly IReadOnlyList<Vente> VentesDeReference =
    [
        Produit(Vente(id: 1, ordinateurId: 2, quantite: 1, prixUnitaire: 1399m, utilisateurId: 2, dateVente: Le(2026, 12, 10)), "Apple", "MacBook Air M3"),
        Produit(Vente(id: 2, ordinateurId: 4, quantite: 2, prixUnitaire: 549m, utilisateurId: 3, dateVente: Le(2026, 12, 1)), "HP", "EliteBook 840 G8"),
        Produit(Vente(id: 3, ordinateurId: 2, quantite: 1, prixUnitaire: 1399m, utilisateurId: 2, dateVente: Le(2026, 11, 20)), "Apple", "MacBook Air (ancien libellé)"),
        Produit(Vente(id: 4, ordinateurId: 6, quantite: 3, prixUnitaire: 299m, utilisateurId: 4, dateVente: Le(2026, 11, 5)), "Acer", "Aspire 5"),
        Produit(Vente(id: 5, ordinateurId: 1, quantite: 1, prixUnitaire: 1499m, utilisateurId: 3, dateVente: Le(2026, 10, 3)), "Dell", "XPS 13 9340")
    ];

    public StatistiquesServiceTests()
    {
        service = new StatistiquesService(repository.Object, HorlogeFixe(), NullLogger<StatistiquesService>.Instance);
        repository.Setup(r => r.ListerAsync()).ReturnsAsync(VentesDeReference);
    }

    private static DateTime Le(int annee, int mois, int jour) => new(annee, mois, jour, 12, 0, 0, DateTimeKind.Utc);

    private static Vente Produit(Vente vente, string marque, string modele)
    {
        vente.Marque = marque;
        vente.Modele = modele;
        return vente;
    }

    private void AucuneVente() => repository.Setup(r => r.ListerAsync()).ReturnsAsync([]);

    // ---------- Chiffre d'affaires ----------

    [Fact]
    public async Task CalculerChiffreAffaires_SansPeriode_TotaliseEtDetailleParMoisDansLOrdre()
    {
        var resultat = await service.CalculerChiffreAffairesAsync();

        Assert.Equal(6292m, resultat.Total);
        Assert.Equal(5, resultat.NombreVentes);
        Assert.Equal(
            [(2026, 10, 1499m, 1), (2026, 11, 2296m, 2), (2026, 12, 2497m, 2)],
            resultat.ParMois.Select(m => (m.Annee, m.Mois, m.Montant, m.NombreVentes)));
    }

    [Fact]
    public async Task CalculerChiffreAffaires_SurUnePeriode_NeGardeQueLesVentesIncluses()
    {
        var resultat = await service.CalculerChiffreAffairesAsync(new DateOnly(2026, 11, 5), new DateOnly(2026, 12, 1));

        Assert.Equal(897m + 1399m + 1098m, resultat.Total);
        Assert.Equal(3, resultat.NombreVentes);
        Assert.Equal(new DateOnly(2026, 11, 5), resultat.Debut);
    }

    [Fact]
    public async Task CalculerChiffreAffaires_SansVente_RenvoieZero()
    {
        AucuneVente();

        var resultat = await service.CalculerChiffreAffairesAsync();

        Assert.Equal(0m, resultat.Total);
        Assert.Empty(resultat.ParMois);
    }

    // ---------- Top des produits ----------

    [Fact]
    public async Task ObtenirTopProduits_ClasseParQuantitePuisParChiffreAffaires()
    {
        var top = await service.ObtenirTopProduitsAsync(10);

        // Acer : 3 unités ; Apple et HP : 2 unités, départagés par le CA (2 798 € > 1 098 €) ; Dell : 1 unité
        Assert.Equal([6, 2, 4, 1], top.Select(p => p.OrdinateurId));
        Assert.Equal([1, 2, 3, 4], top.Select(p => p.Rang));
        Assert.Equal((2, 2798m), (top[1].QuantiteVendue, top[1].ChiffreAffaires));
    }

    [Fact]
    public async Task ObtenirTopProduits_LimiteAuNombreDemande()
    {
        var top = await service.ObtenirTopProduitsAsync(2);

        Assert.Equal(2, top.Count);
    }

    [Fact]
    public async Task ObtenirTopProduits_AfficheLeLibelleDeLaVenteLaPlusRecente()
    {
        var top = await service.ObtenirTopProduitsAsync(5);

        Assert.Equal("MacBook Air M3", top.Single(p => p.OrdinateurId == 2).Modele);
    }

    // ---------- Statistiques générales ----------

    [Fact]
    public async Task ObtenirStatistiques_CalculeLesIndicateurs()
    {
        var statistiques = await service.ObtenirStatistiquesAsync();

        Assert.Equal(5, statistiques.NombreVentes);
        Assert.Equal(8, statistiques.NombreUnitesVendues);
        Assert.Equal(6292m, statistiques.ChiffreAffairesTotal);
        Assert.Equal(1258.40m, statistiques.PanierMoyen);
        Assert.Equal(2497m, statistiques.ChiffreAffairesMoisEnCours);
        Assert.Equal(2296m, statistiques.ChiffreAffairesMoisPrecedent);
        Assert.Equal(8.8m, statistiques.EvolutionMensuellePourcentage);
    }

    [Fact]
    public async Task ObtenirStatistiques_DesigneLeMeilleurVendeurEtLeProduitLePlusVendu()
    {
        var statistiques = await service.ObtenirStatistiquesAsync();

        Assert.Equal(new(2, 2, 2798m), statistiques.MeilleurVendeur);
        Assert.Equal(6, statistiques.ProduitLePlusVendu?.OrdinateurId);
    }

    [Fact]
    public async Task ObtenirStatistiques_SansVente_RenvoieDesValeursNeutres()
    {
        AucuneVente();

        var statistiques = await service.ObtenirStatistiquesAsync();

        Assert.Equal(0, statistiques.NombreVentes);
        Assert.Equal(0m, statistiques.PanierMoyen);
        Assert.Null(statistiques.EvolutionMensuellePourcentage);
        Assert.Null(statistiques.MeilleurVendeur);
        Assert.Null(statistiques.ProduitLePlusVendu);
    }

    // ---------- Exports ----------

    [Fact]
    public async Task ExporterChiffreAffairesCsv_UneLigneParMois()
    {
        var csv = await service.ExporterChiffreAffairesCsvAsync();

        var lignes = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Année;Mois;Nombre de ventes;Chiffre d'affaires (€)", lignes[0]);
        Assert.Equal("2026;12;2;2497,00", lignes[^1]);
    }

    [Fact]
    public async Task ExporterTopProduitsCsv_ContientLeClassement()
    {
        var csv = await service.ExporterTopProduitsCsvAsync(1);

        var lignes = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(["Rang;Ordinateur;Marque;Modèle;Quantité vendue;Chiffre d'affaires (€)", "1;6;Acer;Aspire 5;3;897,00"], lignes);
    }
}
