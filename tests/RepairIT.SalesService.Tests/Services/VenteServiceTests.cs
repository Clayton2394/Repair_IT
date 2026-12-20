using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos.Ventes;
using RepairIT.Shared.Models;
using static RepairIT.SalesService.Tests.VenteFabrique;

namespace RepairIT.SalesService.Tests.Services;

public class VenteServiceTests
{
    private readonly Mock<IVenteRepository> repository = new();
    private readonly VenteService service;

    public VenteServiceTests() =>
        service = new VenteService(repository.Object, HorlogeFixe(),
            Options.Create(new VentesOptions { QuantiteMaximaleParVente = 5 }),
            NullLogger<VenteService>.Instance);

    /// <summary>Historique de référence : 3 ventes à des dates, clients, vendeurs et ordinateurs différents.</summary>
    private void AvecHistorique() =>
        repository.Setup(r => r.ListerAsync()).ReturnsAsync(
        [
            Vente(id: 3, clientId: 1, utilisateurId: 2, ordinateurId: 2, dateVente: new DateTime(2026, 12, 10, 18, 30, 0, DateTimeKind.Utc)),
            Vente(id: 2, clientId: 2, utilisateurId: 3, ordinateurId: 4, dateVente: new DateTime(2026, 11, 30, 9, 0, 0, DateTimeKind.Utc)),
            Vente(id: 1, clientId: 1, utilisateurId: 3, ordinateurId: 4, dateVente: new DateTime(2026, 10, 5, 12, 0, 0, DateTimeKind.Utc))
        ]);

    private static VenteSaisieDto Saisie(int quantite = 2, decimal prixUnitaire = 549.99m) => new()
    {
        ClientId = 3,
        UtilisateurId = 4,
        OrdinateurId = 4,
        Marque = " HP ",
        Modele = " EliteBook 840 G8 ",
        Quantite = quantite,
        PrixUnitaire = prixUnitaire
    };

    [Fact]
    public async Task ListerAsync_SansFiltre_RenvoieToutDansLOrdreDuRepository()
    {
        AvecHistorique();

        var ventes = await service.ListerAsync(new FiltreVentesDto());

        Assert.Equal([3, 2, 1], ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task ListerAsync_FiltreParPeriode_BornesIncluses()
    {
        AvecHistorique();

        var ventes = await service.ListerAsync(new FiltreVentesDto
        {
            Debut = new DateOnly(2026, 11, 30),
            Fin = new DateOnly(2026, 12, 10)
        });

        Assert.Equal([3, 2], ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task ListerAsync_FiltreParClient()
    {
        AvecHistorique();

        var ventes = await service.ListerAsync(new FiltreVentesDto { ClientId = 1 });

        Assert.Equal([3, 1], ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task ListerAsync_CriteresCombines()
    {
        AvecHistorique();

        var ventes = await service.ListerAsync(new FiltreVentesDto { UtilisateurId = 3, OrdinateurId = 4, Debut = new DateOnly(2026, 11, 1) });

        Assert.Equal([2], ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task ObtenirAsync_Inexistante_RenvoieNull()
    {
        repository.Setup(r => r.TrouverParIdAsync(9)).ReturnsAsync((Vente?)null);

        Assert.Null(await service.ObtenirAsync(9));
    }

    [Fact]
    public async Task ObtenirAsync_Existante_RenvoieLeDto()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(Vente(quantite: 3));

        Assert.Equal(3, (await service.ObtenirAsync(1))?.Quantite);
    }

    [Fact]
    public async Task EnregistrerAsync_CalculeLeMontantEtDateLaVente()
    {
        Vente? enregistree = null;
        repository.Setup(r => r.AjouterAsync(It.IsAny<Vente>()))
            .Callback<Vente>(v => enregistree = v)
            .ReturnsAsync((Vente v) => v);

        var dto = await service.EnregistrerAsync(Saisie(quantite: 2, prixUnitaire: 549.99m));

        Assert.NotNull(enregistree);
        Assert.Equal(1099.98m, enregistree.Montant);
        Assert.Equal(DateFixe, enregistree.DateVente);
        Assert.Equal("HP", enregistree.Marque);
        Assert.Equal("EliteBook 840 G8", enregistree.Modele);
        Assert.Equal(3, dto.ClientId);
        Assert.Equal(4, dto.UtilisateurId);
    }

    [Fact]
    public async Task EnregistrerAsync_QuantiteAuMaximum_EstAcceptee()
    {
        repository.Setup(r => r.AjouterAsync(It.IsAny<Vente>())).ReturnsAsync((Vente v) => v);

        var dto = await service.EnregistrerAsync(Saisie(quantite: 5));

        Assert.Equal(5, dto.Quantite);
    }

    [Fact]
    public async Task EnregistrerAsync_QuantiteAuDelaDuMaximumConfigure_EstRefuseeSansEnregistrer()
    {
        var exception = await Assert.ThrowsAsync<VenteRefuseeException>(() => service.EnregistrerAsync(Saisie(quantite: 6)));

        Assert.Contains("(5)", exception.Message);
        repository.Verify(r => r.AjouterAsync(It.IsAny<Vente>()), Times.Never);
    }

    [Fact]
    public async Task ExporterCsvAsync_ContientLesVentesFiltrees()
    {
        AvecHistorique();

        var csv = await service.ExporterCsvAsync(new FiltreVentesDto { ClientId = 2 });

        Assert.StartsWith("Id;Date de vente;Client;Vendeur;Ordinateur;Marque;Modèle;Quantité;Prix unitaire;Montant", csv);
        Assert.Contains("2;2026-11-30 09:00;2;3;4;Apple;MacBook Air M3;1;1399,00;1399,00", csv);
        Assert.DoesNotContain("2026-12-10", csv);
    }

    [Theory]
    [InlineData(1, 1399, 1399)]
    [InlineData(3, 0.335, 1.01)]
    [InlineData(2, 549.99, 1099.98)]
    public void CalculerMontant_MultiplieEtArrondiAuCentime(int quantite, decimal prix, decimal attendu)
    {
        Assert.Equal(attendu, VenteMapper.CalculerMontant(quantite, prix));
    }
}
