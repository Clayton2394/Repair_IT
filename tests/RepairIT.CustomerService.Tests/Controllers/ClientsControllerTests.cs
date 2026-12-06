using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.CustomerService.Controllers;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos.Clients;
using static RepairIT.CustomerService.Tests.ClientFabrique;

namespace RepairIT.CustomerService.Tests.Controllers;

public class ClientsControllerTests
{
    private readonly Mock<IClientService> service = new();
    private readonly ClientsController controleur;

    public ClientsControllerTests() => controleur = new ClientsController(service.Object);

    private static ClientDto Dto(int id = 1) => Client(id).VersDto();

    [Fact]
    public async Task Lister_RenvoieOk()
    {
        service.Setup(s => s.ListerAsync()).ReturnsAsync([Dto()]);

        Assert.IsType<OkObjectResult>((await controleur.Lister()).Result);
    }

    [Fact]
    public async Task Obtenir_Inexistant_RenvoieNotFound()
    {
        service.Setup(s => s.ObtenirAsync(4)).ReturnsAsync((ClientDto?)null);

        Assert.IsType<NotFoundResult>((await controleur.Obtenir(4)).Result);
    }

    [Fact]
    public async Task Obtenir_Existant_RenvoieOk()
    {
        service.Setup(s => s.ObtenirAsync(1)).ReturnsAsync(Dto());

        Assert.IsType<OkObjectResult>((await controleur.Obtenir(1)).Result);
    }

    [Fact]
    public async Task Creer_RenvoieCreated()
    {
        service.Setup(s => s.CreerAsync(It.IsAny<ClientSaisieDto>())).ReturnsAsync(Dto(6));

        var resultat = await controleur.Creer(Saisie());

        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(6, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task Creer_EmailDejaUtilise_RenvoieConflict()
    {
        service.Setup(s => s.CreerAsync(It.IsAny<ClientSaisieDto>()))
            .ThrowsAsync(new EmailDejaUtiliseException("julien@exemple.fr"));

        var resultat = await controleur.Creer(Saisie());

        var conflit = Assert.IsType<ConflictObjectResult>(resultat.Result);
        var probleme = Assert.IsType<ProblemDetails>(conflit.Value);
        Assert.Contains("julien@exemple.fr", probleme.Detail);
    }

    [Fact]
    public async Task Modifier_Existant_RenvoieOk()
    {
        service.Setup(s => s.ModifierAsync(2, It.IsAny<ClientSaisieDto>())).ReturnsAsync(Dto(2));

        Assert.IsType<OkObjectResult>((await controleur.Modifier(2, Saisie())).Result);
    }

    [Fact]
    public async Task Modifier_Inexistant_RenvoieNotFound()
    {
        service.Setup(s => s.ModifierAsync(2, It.IsAny<ClientSaisieDto>())).ReturnsAsync((ClientDto?)null);

        Assert.IsType<NotFoundResult>((await controleur.Modifier(2, Saisie())).Result);
    }

    [Fact]
    public async Task Modifier_EmailDejaUtilise_RenvoieConflict()
    {
        service.Setup(s => s.ModifierAsync(2, It.IsAny<ClientSaisieDto>()))
            .ThrowsAsync(new EmailDejaUtiliseException("julien@exemple.fr"));

        Assert.IsType<ConflictObjectResult>((await controleur.Modifier(2, Saisie())).Result);
    }

    [Fact]
    public async Task Exporter_RenvoieUnFichierCsv()
    {
        service.Setup(s => s.ExporterCsvAsync()).ReturnsAsync("Id;Nom\n");

        var fichier = Assert.IsType<FileContentResult>(await controleur.Exporter());

        Assert.Equal("clients.csv", fichier.FileDownloadName);
        Assert.Equal("text/csv", fichier.ContentType);
    }
}
