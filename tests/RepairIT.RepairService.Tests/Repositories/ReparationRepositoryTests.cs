using RepairIT.RepairService.Data;
using RepairIT.RepairService.Repositories;
using RepairIT.Shared.Enums;
using static RepairIT.RepairService.Tests.ReparationFabrique;

namespace RepairIT.RepairService.Tests.Repositories;

public class ReparationRepositoryTests : IDisposable
{
    private readonly ReparationsDbContext contexte = ContexteEnMemoire();
    private readonly ReparationRepository repository;

    public ReparationRepositoryTests()
    {
        repository = new ReparationRepository(contexte);
        contexte.Reparations.AddRange(
            Reparation(id: 1, statut: StatutReparation.EnCours, dateDepot: DateFixe.AddDays(-3)),
            Reparation(id: 2, statut: StatutReparation.EnAttente, dateDepot: DateFixe.AddDays(-1)),
            Reparation(id: 3, statut: StatutReparation.Annule, archivee: true, dateDepot: DateFixe.AddDays(-2)));
        contexte.SaveChanges();
        contexte.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ListerAsync_ParDefaut_ExclutLesArchiveesEtTrieDuPlusRecent()
    {
        var reparations = await repository.ListerAsync();

        Assert.Equal([2, 1], reparations.Select(r => r.Id));
    }

    [Fact]
    public async Task ListerAsync_AvecArchivees_RenvoieTout()
    {
        var reparations = await repository.ListerAsync(inclureArchivees: true);

        Assert.Equal([2, 3, 1], reparations.Select(r => r.Id));
    }

    [Theory]
    [InlineData(StatutReparation.EnCours, false, 1)]
    [InlineData(StatutReparation.Annule, false, 0)]
    [InlineData(StatutReparation.Annule, true, 1)]
    public async Task ListerAsync_FiltreParStatut(StatutReparation statut, bool inclureArchivees, int nombreAttendu)
    {
        var reparations = await repository.ListerAsync(statut, inclureArchivees);

        Assert.Equal(nombreAttendu, reparations.Count);
    }

    [Fact]
    public async Task AjouterAsync_AttribueUnIdentifiant()
    {
        var ajoutee = await repository.AjouterAsync(Reparation(id: 0));

        Assert.True(ajoutee.Id > 0);
        Assert.Equal(4, contexte.Reparations.Count());
    }

    [Fact]
    public async Task MettreAJourAsync_PersisteLesModifications()
    {
        var reparation = (await repository.TrouverParIdAsync(1))!;
        reparation.Statut = StatutReparation.Termine;
        reparation.DateCloture = DateFixe;

        await repository.MettreAJourAsync(reparation);
        contexte.ChangeTracker.Clear();

        var relue = (await repository.TrouverParIdAsync(1))!;
        Assert.Equal(StatutReparation.Termine, relue.Statut);
        Assert.True(relue.EstCloturee);
    }

    public void Dispose() => contexte.Dispose();
}
