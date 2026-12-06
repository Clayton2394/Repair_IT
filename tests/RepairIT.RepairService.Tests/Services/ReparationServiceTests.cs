using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Repositories;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;
using static RepairIT.RepairService.Tests.ReparationFabrique;

namespace RepairIT.RepairService.Tests.Services;

public class ReparationServiceTests
{
    private readonly Mock<IReparationRepository> repository = new();
    private readonly ReparationService service;

    public ReparationServiceTests() =>
        service = new ReparationService(repository.Object, HorlogeFixe(), NullLogger<ReparationService>.Instance);

    [Fact]
    public async Task ListerAsync_TransmetLesFiltresEtConvertitEnDto()
    {
        repository.Setup(r => r.ListerAsync(StatutReparation.EnCours, true))
            .ReturnsAsync([Reparation(id: 8, statut: StatutReparation.EnCours)]);

        var resultat = await service.ListerAsync(StatutReparation.EnCours, inclureArchivees: true);

        Assert.Equal(8, Assert.Single(resultat).Id);
    }

    [Fact]
    public async Task ObtenirAsync_Inexistante_RenvoieNull()
    {
        repository.Setup(r => r.TrouverParIdAsync(9)).ReturnsAsync((Reparation?)null);

        Assert.Null(await service.ObtenirAsync(9));
    }

    [Fact]
    public async Task ObtenirAsync_Existante_RenvoieLeDto()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(Reparation(id: 1));

        Assert.Equal(TypeReparation.ChangementSsd, (await service.ObtenirAsync(1))?.TypeReparation);
    }

    [Fact]
    public async Task EnregistrerAsync_CreeUneReparationEnAttenteDateeDuJour()
    {
        Reparation? enregistree = null;
        repository.Setup(r => r.AjouterAsync(It.IsAny<Reparation>()))
            .Callback<Reparation>(r => enregistree = r)
            .ReturnsAsync((Reparation r) => r);

        var dto = await service.EnregistrerAsync(Saisie());

        Assert.NotNull(enregistree);
        Assert.Equal(StatutReparation.EnAttente, enregistree.Statut);
        Assert.Equal(DateFixe, enregistree.DateDepot);
        Assert.Null(enregistree.DateCloture);
        Assert.False(enregistree.EstArchivee);
        Assert.Equal(180m, enregistree.Montant);
        Assert.Equal("Écran fissuré", enregistree.Description);
        Assert.Equal(4, dto.ClientId);
    }

    [Fact]
    public async Task ChangerStatutAsync_Autorise_SauvegardeLeNouveauStatut()
    {
        var reparation = Reparation(statut: StatutReparation.EnAttente);
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(reparation);

        var dto = await service.ChangerStatutAsync(1, StatutReparation.Diagnostic);

        Assert.Equal(StatutReparation.Diagnostic, dto?.Statut);
        repository.Verify(r => r.MettreAJourAsync(reparation), Times.Once);
    }

    [Fact]
    public async Task ChangerStatutAsync_Inexistante_RenvoieNull()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync((Reparation?)null);

        Assert.Null(await service.ChangerStatutAsync(1, StatutReparation.EnCours));
        repository.Verify(r => r.MettreAJourAsync(It.IsAny<Reparation>()), Times.Never);
    }

    [Fact]
    public async Task CloturerAsync_FixeLeStatutLaDateEtLeMontant()
    {
        var reparation = Reparation(statut: StatutReparation.EnCours);
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(reparation);

        var dto = await service.CloturerAsync(1, 149.90m);

        Assert.Equal(StatutReparation.Termine, dto?.Statut);
        Assert.Equal(DateFixe, dto?.DateCloture);
        Assert.Equal(149.90m, dto?.Montant);
        repository.Verify(r => r.MettreAJourAsync(reparation), Times.Once);
    }

    [Fact]
    public async Task CloturerAsync_ReparationAnnulee_LeveUneExceptionSansSauvegarder()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(Reparation(statut: StatutReparation.Annule));

        await Assert.ThrowsAsync<RegleMetierException>(() => service.CloturerAsync(1, 50m));

        repository.Verify(r => r.MettreAJourAsync(It.IsAny<Reparation>()), Times.Never);
    }

    [Fact]
    public async Task ArchiverAsync_ReparationCloturee_LaMarqueArchivee()
    {
        var reparation = Terminee();
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(reparation);

        var dto = await service.ArchiverAsync(1);

        Assert.True(dto?.EstArchivee);
        repository.Verify(r => r.MettreAJourAsync(reparation), Times.Once);
    }

    [Fact]
    public async Task ArchiverAsync_ReparationEnCours_LeveUneException()
    {
        repository.Setup(r => r.TrouverParIdAsync(1)).ReturnsAsync(Reparation(statut: StatutReparation.EnCours));

        await Assert.ThrowsAsync<RegleMetierException>(() => service.ArchiverAsync(1));
    }

    [Fact]
    public async Task ExporterCsvAsync_InclutLesReparationsArchivees()
    {
        repository.Setup(r => r.ListerAsync(null, true))
            .ReturnsAsync([Reparation(id: 3, statut: StatutReparation.Annule, archivee: true)]);

        var csv = await service.ExporterCsvAsync();

        Assert.StartsWith("Id;Date de dépôt;Date de clôture;Type;Statut", csv);
        Assert.Contains(";ChangementSsd;Annule;100,00;1;2;3;Oui", csv);
    }
}
