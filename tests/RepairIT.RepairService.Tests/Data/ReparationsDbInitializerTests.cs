using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Enums;
using static RepairIT.RepairService.Tests.ReparationFabrique;

namespace RepairIT.RepairService.Tests.Data;

public class ReparationsDbInitializerTests
{
    private static ReparationsDbInitializer Initialiseur(ReparationsDbContext contexte, bool creer = true, bool demo = true) =>
        new(contexte,
            Options.Create(new BaseDeDonneesOptions { CreerAuDemarrage = creer, InjecterDonneesDeDemo = demo }),
            NullLogger<ReparationsDbInitializer>.Instance);

    [Fact]
    public async Task InitialiserAsync_BaseVide_InsereUneReparationParStatut()
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(Enum.GetValues<StatutReparation>().Order(), contexte.Reparations.Select(r => r.Statut).ToList().Order());
    }

    [Fact]
    public void CreerReparationsDeDemo_SeulesLesTermineesEtLivreesSontCloturees()
    {
        var reparations = ReparationsDbInitializer.CreerReparationsDeDemo(DateFixe);

        Assert.All(reparations, r => Assert.Equal(
            r.Statut is StatutReparation.Termine or StatutReparation.Livre, r.EstCloturee));
    }

    [Fact]
    public async Task InitialiserAsync_BaseDejaRemplie_NeDupliquePas()
    {
        using var contexte = ContexteEnMemoire();
        contexte.Reparations.Add(Reparation());
        await contexte.SaveChangesAsync();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(1, contexte.Reparations.Count());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task InitialiserAsync_DesactiveParConfiguration_NInsereRien(bool creer, bool demo)
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte, creer, demo).InitialiserAsync();

        Assert.Empty(contexte.Reparations);
    }
}
