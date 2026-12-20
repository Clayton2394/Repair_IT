using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos.Ventes;
using static RepairIT.SalesService.Tests.VenteFabrique;

namespace RepairIT.SalesService.Tests.Controllers;

public class VentesControllerTests
{
    private readonly Mock<IVenteService> service = new();
    private readonly VentesController controleur;

    public VentesControllerTests() => controleur = new VentesController(service.Object);

    private static VenteDto Dto(int id = 1) => Vente(id).VersDto();

    private static VenteSaisieDto Saisie() => new()
    {
        ClientId = 1, UtilisateurId = 2, OrdinateurId = 2, Marque = "Apple", Modele = "MacBook Air M3",
        Quantite = 1, PrixUnitaire = 1399m
    };

    private static readonly FiltreVentesDto PeriodeInversee = new()
    {
        Debut = new DateOnly(2026, 12, 31),
        Fin = new DateOnly(2026, 12, 1)
    };

    [Fact]
    public async Task Lister_RenvoieOkEtTransmetLeFiltre()
    {
        var filtre = new FiltreVentesDto { ClientId = 1 };
        service.Setup(s => s.ListerAsync(filtre)).ReturnsAsync([Dto()]);

        Assert.IsType<OkObjectResult>((await controleur.Lister(filtre)).Result);
        service.Verify(s => s.ListerAsync(filtre), Times.Once);
    }

    [Fact]
    public async Task Lister_PeriodeInversee_RenvoieBadRequestSansAppelerLeService()
    {
        var resultat = await controleur.Lister(PeriodeInversee);

        var requete = Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal("Période invalide", Assert.IsType<ProblemDetails>(requete.Value).Title);
        service.Verify(s => s.ListerAsync(It.IsAny<FiltreVentesDto>()), Times.Never);
    }

    [Fact]
    public async Task Obtenir_Inexistante_RenvoieNotFound()
    {
        service.Setup(s => s.ObtenirAsync(4)).ReturnsAsync((VenteDto?)null);

        Assert.IsType<NotFoundResult>((await controleur.Obtenir(4)).Result);
    }

    [Fact]
    public async Task Obtenir_Existante_RenvoieOk()
    {
        service.Setup(s => s.ObtenirAsync(1)).ReturnsAsync(Dto());

        Assert.IsType<OkObjectResult>((await controleur.Obtenir(1)).Result);
    }

    [Fact]
    public async Task Enregistrer_RenvoieCreated()
    {
        service.Setup(s => s.EnregistrerAsync(It.IsAny<VenteSaisieDto>())).ReturnsAsync(Dto(25));

        var resultat = await controleur.Enregistrer(Saisie());

        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(25, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task Enregistrer_VenteRefusee_RenvoieBadRequestAvecLeMotif()
    {
        service.Setup(s => s.EnregistrerAsync(It.IsAny<VenteSaisieDto>()))
            .ThrowsAsync(new VenteRefuseeException("Quantité trop élevée."));

        var resultat = await controleur.Enregistrer(Saisie());

        var requete = Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal("Quantité trop élevée.", Assert.IsType<ProblemDetails>(requete.Value).Detail);
    }

    [Fact]
    public async Task Exporter_RenvoieUnFichierCsv()
    {
        service.Setup(s => s.ExporterCsvAsync(It.IsAny<FiltreVentesDto>())).ReturnsAsync("Id;Montant\n");

        var fichier = Assert.IsType<FileContentResult>(await controleur.Exporter(new FiltreVentesDto()));

        Assert.Equal("ventes.csv", fichier.FileDownloadName);
        Assert.Equal("text/csv", fichier.ContentType);
    }

    [Fact]
    public async Task Exporter_PeriodeInversee_RenvoieBadRequest()
    {
        Assert.IsType<BadRequestObjectResult>(await controleur.Exporter(PeriodeInversee));
        service.Verify(s => s.ExporterCsvAsync(It.IsAny<FiltreVentesDto>()), Times.Never);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("2026-12-01", null, true)]
    [InlineData("2026-12-01", "2026-12-01", true)]
    [InlineData("2026-12-02", "2026-12-01", false)]
    public void PeriodeValide_DebutAvantOuEgalALaFin(string? debut, string? fin, bool attendu)
    {
        var filtre = new FiltreVentesDto
        {
            Debut = debut is null ? null : DateOnly.Parse(debut),
            Fin = fin is null ? null : DateOnly.Parse(fin)
        };

        Assert.Equal(attendu, filtre.PeriodeValide);
    }
}
