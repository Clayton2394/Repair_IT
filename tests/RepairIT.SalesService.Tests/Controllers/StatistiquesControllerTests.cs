using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos.Statistiques;

namespace RepairIT.SalesService.Tests.Controllers;

public class StatistiquesControllerTests
{
    private static readonly DateOnly Debut = new(2026, 11, 1);
    private static readonly DateOnly Fin = new(2026, 11, 30);

    private readonly Mock<IStatistiquesService> service = new();
    private readonly StatistiquesController controleur;

    public StatistiquesControllerTests() => controleur = new StatistiquesController(service.Object);

    [Fact]
    public async Task Obtenir_RenvoieLesStatistiques()
    {
        service.Setup(s => s.ObtenirStatistiquesAsync())
            .ReturnsAsync(new StatistiquesVentesDto(0, 0, 0, 0, 0, 0, null, null, null));

        Assert.IsType<OkObjectResult>((await controleur.Obtenir()).Result);
    }

    [Fact]
    public async Task ChiffreAffaires_PeriodeValide_TransmetLesBornes()
    {
        service.Setup(s => s.CalculerChiffreAffairesAsync(Debut, Fin))
            .ReturnsAsync(new ChiffreAffairesDto(Debut, Fin, 100m, 1, []));

        var resultat = await controleur.ChiffreAffaires(Debut, Fin);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(100m, Assert.IsType<ChiffreAffairesDto>(ok.Value).Total);
    }

    [Fact]
    public async Task ChiffreAffaires_DebutApresFin_RenvoieBadRequest()
    {
        var resultat = await controleur.ChiffreAffaires(Fin, Debut);

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        service.Verify(s => s.CalculerChiffreAffairesAsync(It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>()), Times.Never);
    }

    [Fact]
    public async Task ExporterChiffreAffaires_RenvoieUnFichierCsv()
    {
        service.Setup(s => s.ExporterChiffreAffairesCsvAsync(null, null)).ReturnsAsync("Année;Mois\n");

        var fichier = Assert.IsType<FileContentResult>(await controleur.ExporterChiffreAffaires(null, null));

        Assert.Equal("chiffre-affaires.csv", fichier.FileDownloadName);
        Assert.Equal("text/csv", fichier.ContentType);
    }

    [Fact]
    public async Task ExporterChiffreAffaires_DebutApresFin_RenvoieBadRequest()
    {
        Assert.IsType<BadRequestObjectResult>(await controleur.ExporterChiffreAffaires(Fin, Debut));
    }

    [Fact]
    public async Task TopProduits_TransmetLeNombreDemande()
    {
        service.Setup(s => s.ObtenirTopProduitsAsync(3)).ReturnsAsync([new TopProduitDto(1, 6, "Acer", "Aspire 5", 3, 897m)]);

        var resultat = await controleur.TopProduits(3);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<TopProduitDto>>(ok.Value));
    }

    [Fact]
    public async Task ExporterTopProduits_RenvoieUnFichierCsv()
    {
        service.Setup(s => s.ExporterTopProduitsCsvAsync(5)).ReturnsAsync("Rang;Marque\n");

        var fichier = Assert.IsType<FileContentResult>(await controleur.ExporterTopProduits());

        Assert.Equal("top-produits.csv", fichier.FileDownloadName);
    }
}
