using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Configuration;
using static RepairIT.SalesService.Tests.VenteFabrique;

namespace RepairIT.SalesService.Tests.Data;

public class VentesDbInitializerTests
{
    private static VentesDbInitializer Initialiseur(VentesDbContext contexte, bool creer = true, bool demo = true) =>
        new(contexte,
            Options.Create(new BaseDeDonneesOptions { CreerAuDemarrage = creer, InjecterDonneesDeDemo = demo }),
            NullLogger<VentesDbInitializer>.Instance);

    [Fact]
    public async Task InitialiserAsync_BaseVide_InsereLesVentesDeDemo()
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(24, contexte.Ventes.Count());
    }

    [Fact]
    public async Task InitialiserAsync_BaseDejaRemplie_NeDupliquePas()
    {
        using var contexte = ContexteEnMemoire();
        contexte.Ventes.Add(Vente());
        await contexte.SaveChangesAsync();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(1, contexte.Ventes.Count());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task InitialiserAsync_DesactiveParConfiguration_NInsereRien(bool creer, bool demo)
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte, creer, demo).InitialiserAsync();

        Assert.Empty(contexte.Ventes);
    }

    [Fact]
    public void CreerVentesDeDemo_MontantsCoherentsEtSurSixMois()
    {
        var ventes = VentesDbInitializer.CreerVentesDeDemo(DateFixe);

        Assert.All(ventes, v => Assert.Equal(v.Quantite * v.PrixUnitaire, v.Montant));
        Assert.All(ventes, v => Assert.InRange(v.DateVente, DateFixe.AddMonths(-6), DateFixe));
        Assert.All(ventes, v => Assert.InRange(v.ClientId, 1, 5));
        Assert.All(ventes, v => Assert.InRange(v.UtilisateurId, 2, 5));
        Assert.Equal(6, ventes.Select(v => v.DateVente.Month).Distinct().Count());
    }
}
