using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.CustomerService.Repositories;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Models;
using static RepairIT.CustomerService.Tests.ClientFabrique;

namespace RepairIT.CustomerService.Tests.Services;

public class ClientServiceTests
{
    private readonly Mock<IClientRepository> repository = new();
    private readonly ClientService service;

    public ClientServiceTests() =>
        service = new ClientService(repository.Object, HorlogeFixe(), NullLogger<ClientService>.Instance);

    [Fact]
    public async Task ListerAsync_ConvertitEnDto()
    {
        repository.Setup(r => r.ListerAsync()).ReturnsAsync([Client(id: 1), Client(id: 2)]);

        var clients = await service.ListerAsync();

        Assert.Equal([1, 2], clients.Select(c => c.Id));
    }

    [Fact]
    public async Task ObtenirAsync_Inexistant_RenvoieNull()
    {
        repository.Setup(r => r.TrouverParIdAsync(9)).ReturnsAsync((Client?)null);

        Assert.Null(await service.ObtenirAsync(9));
    }

    [Fact]
    public async Task ObtenirAsync_Existant_RenvoieLeDto()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(Client(nom: "Laurent"));

        Assert.Equal("Laurent", (await service.ObtenirAsync(1))?.Nom);
    }

    [Fact]
    public async Task CreerAsync_NettoieLaSaisieEtDateLaCreation()
    {
        Client? enregistre = null;
        repository.Setup(r => r.EmailExisteAsync(It.IsAny<string>(), null)).ReturnsAsync(false);
        repository.Setup(r => r.AjouterAsync(It.IsAny<Client>()))
            .Callback<Client>(c => enregistre = c)
            .ReturnsAsync((Client c) => c);

        await service.CreerAsync(Saisie());

        Assert.NotNull(enregistre);
        Assert.Equal("Moreau", enregistre.Nom);
        Assert.Equal("Julien", enregistre.Prenom);
        Assert.Equal("06 23 45 67 89", enregistre.Telephone);
        Assert.Equal("8 avenue Jean Jaurès, 69007 Lyon", enregistre.AdressePostale);
        Assert.Equal("julien.moreau@exemple.fr", enregistre.Email);
        Assert.Equal(DateFixe, enregistre.DateCreation);
    }

    [Fact]
    public async Task CreerAsync_EmailDejaUtilise_LeveUneExceptionSansEnregistrer()
    {
        repository.Setup(r => r.EmailExisteAsync("julien.moreau@exemple.fr", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<EmailDejaUtiliseException>(() => service.CreerAsync(Saisie()));

        repository.Verify(r => r.AjouterAsync(It.IsAny<Client>()), Times.Never);
    }

    [Fact]
    public async Task ModifierAsync_Existant_AppliqueLaSaisieSansToucherALaDateDeCreation()
    {
        var client = Client(id: 3);
        repository.Setup(r => r.TrouverParIdAsync(3)).ReturnsAsync(client);
        repository.Setup(r => r.EmailExisteAsync("julien.moreau@exemple.fr", 3)).ReturnsAsync(false);

        var dto = await service.ModifierAsync(3, Saisie());

        Assert.Equal(3, dto?.Id);
        Assert.Equal("Moreau", dto?.Nom);
        Assert.Equal("julien.moreau@exemple.fr", dto?.Email);
        Assert.Equal(DateFixe, dto?.DateCreation);
        repository.Verify(r => r.MettreAJourAsync(client), Times.Once);
    }

    [Fact]
    public async Task ModifierAsync_Inexistant_RenvoieNullSansSauvegarder()
    {
        repository.Setup(r => r.TrouverParIdAsync(4)).ReturnsAsync((Client?)null);

        Assert.Null(await service.ModifierAsync(4, Saisie()));
        repository.Verify(r => r.MettreAJourAsync(It.IsAny<Client>()), Times.Never);
    }

    [Fact]
    public async Task ModifierAsync_EmailDUnAutreClient_LeveUneExceptionSansSauvegarder()
    {
        var client = Client(id: 3);
        repository.Setup(r => r.TrouverParIdAsync(3)).ReturnsAsync(client);
        repository.Setup(r => r.EmailExisteAsync("julien.moreau@exemple.fr", 3)).ReturnsAsync(true);

        await Assert.ThrowsAsync<EmailDejaUtiliseException>(() => service.ModifierAsync(3, Saisie()));

        Assert.Equal("Dubois", client.Nom);
        repository.Verify(r => r.MettreAJourAsync(It.IsAny<Client>()), Times.Never);
    }

    [Fact]
    public async Task ExporterCsvAsync_ContientLesClients()
    {
        repository.Setup(r => r.ListerAsync()).ReturnsAsync([Client()]);

        var csv = await service.ExporterCsvAsync();

        Assert.StartsWith("Id;Nom;Prénom;Téléphone;Adresse postale;Email;Date de création", csv);
        Assert.Contains("1;Dubois;Camille;06 12 34 56 78;12 rue de la Paix, 75002 Paris;camille@exemple.fr;2026-12-01 09:00", csv);
    }
}
