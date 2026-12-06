using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;
using static RepairIT.RepairService.Tests.ReparationFabrique;

namespace RepairIT.RepairService.Tests.Controllers;

public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> service = new();
    private readonly ReparationsController controleur;

    public ReparationsControllerTests() => controleur = new ReparationsController(service.Object);

    private static ReparationDto Dto(int id = 1) => Reparation(id).VersDto();

    [Fact]
    public async Task Lister_TransmetLesFiltres()
    {
        service.Setup(s => s.ListerAsync(StatutReparation.EnCours, true)).ReturnsAsync([Dto()]);

        var resultat = await controleur.Lister(StatutReparation.EnCours, archivees: true);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<ReparationDto>>(ok.Value));
    }

    [Fact]
    public async Task Obtenir_Inexistante_RenvoieNotFound()
    {
        service.Setup(s => s.ObtenirAsync(5)).ReturnsAsync((ReparationDto?)null);

        Assert.IsType<NotFoundResult>((await controleur.Obtenir(5)).Result);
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
        service.Setup(s => s.EnregistrerAsync(It.IsAny<ReparationSaisieDto>())).ReturnsAsync(Dto(12));

        var resultat = await controleur.Enregistrer(Saisie());

        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(12, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task ChangerStatut_Autorise_RenvoieOk()
    {
        service.Setup(s => s.ChangerStatutAsync(1, StatutReparation.EnCours)).ReturnsAsync(Dto());

        var resultat = await controleur.ChangerStatut(1, new ChangementStatutDto(StatutReparation.EnCours));

        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_Inexistante_RenvoieNotFound()
    {
        service.Setup(s => s.CloturerAsync(7, 90m)).ReturnsAsync((ReparationDto?)null);

        var resultat = await controleur.Cloturer(7, new ClotureReparationDto(90m));

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_RegleMetierEnfreinte_RenvoieConflictAvecLeMotif()
    {
        service.Setup(s => s.CloturerAsync(1, 90m))
            .ThrowsAsync(new RegleMetierException("Impossible de clôturer une réparation annulée."));

        var resultat = await controleur.Cloturer(1, new ClotureReparationDto(90m));

        var conflit = Assert.IsType<ConflictObjectResult>(resultat.Result);
        Assert.Equal("Impossible de clôturer une réparation annulée.", Assert.IsType<ProblemDetails>(conflit.Value).Detail);
    }

    [Fact]
    public async Task Archiver_Autorise_RenvoieOk()
    {
        service.Setup(s => s.ArchiverAsync(1)).ReturnsAsync(Dto());

        Assert.IsType<OkObjectResult>((await controleur.Archiver(1)).Result);
    }

    [Fact]
    public async Task Exporter_RenvoieUnFichierCsv()
    {
        service.Setup(s => s.ExporterCsvAsync()).ReturnsAsync("Id;Type\n");

        var fichier = Assert.IsType<FileContentResult>(await controleur.Exporter());

        Assert.Equal("reparations.csv", fichier.FileDownloadName);
    }
}
