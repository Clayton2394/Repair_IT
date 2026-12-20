using RepairIT.SalesService.Data;
using RepairIT.SalesService.Repositories;
using static RepairIT.SalesService.Tests.VenteFabrique;

namespace RepairIT.SalesService.Tests.Repositories;

public class VenteRepositoryTests : IDisposable
{
    private readonly VentesDbContext contexte = ContexteEnMemoire();
    private readonly VenteRepository repository;

    public VenteRepositoryTests()
    {
        repository = new VenteRepository(contexte);
        contexte.Ventes.AddRange(
            Vente(id: 1, dateVente: DateFixe.AddDays(-10)),
            Vente(id: 2, dateVente: DateFixe),
            Vente(id: 3, dateVente: DateFixe.AddDays(-3)));
        contexte.SaveChanges();
        contexte.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ListerAsync_TrieDeLaPlusRecenteALaPlusAncienne()
    {
        var ventes = await repository.ListerAsync();

        Assert.Equal([2, 3, 1], ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task TrouverParIdAsync_Existante_RenvoieLaVente()
    {
        var vente = await repository.TrouverParIdAsync(3);

        Assert.Equal(DateFixe.AddDays(-3), vente?.DateVente);
    }

    [Fact]
    public async Task TrouverParIdAsync_Inexistante_RenvoieNull()
    {
        Assert.Null(await repository.TrouverParIdAsync(99));
    }

    [Fact]
    public async Task AjouterAsync_PersisteLaVente()
    {
        var ajoutee = await repository.AjouterAsync(Vente(id: 0, quantite: 2, prixUnitaire: 549m));
        contexte.ChangeTracker.Clear();

        Assert.True(ajoutee.Id > 0);
        Assert.Equal(1098m, (await repository.TrouverParIdAsync(ajoutee.Id))?.Montant);
    }

    public void Dispose() => contexte.Dispose();
}
