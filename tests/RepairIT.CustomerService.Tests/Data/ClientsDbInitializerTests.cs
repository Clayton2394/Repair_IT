using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Configuration;
using static RepairIT.CustomerService.Tests.ClientFabrique;

namespace RepairIT.CustomerService.Tests.Data;

public class ClientsDbInitializerTests
{
    private static ClientsDbInitializer Initialiseur(ClientsDbContext contexte, bool creer = true, bool demo = true) =>
        new(contexte,
            Options.Create(new BaseDeDonneesOptions { CreerAuDemarrage = creer, InjecterDonneesDeDemo = demo }),
            NullLogger<ClientsDbInitializer>.Instance);

    [Fact]
    public async Task InitialiserAsync_BaseVide_InsereLesClientsDeDemo()
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(5, contexte.Clients.Count());
        Assert.Equal(5, contexte.Clients.Select(c => c.Email).Distinct().Count());
    }

    [Fact]
    public async Task InitialiserAsync_BaseDejaRemplie_NeDupliquePas()
    {
        using var contexte = ContexteEnMemoire();
        contexte.Clients.Add(Client());
        await contexte.SaveChangesAsync();

        await Initialiseur(contexte).InitialiserAsync();

        Assert.Equal(1, contexte.Clients.Count());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task InitialiserAsync_DesactiveParConfiguration_NInsereRien(bool creer, bool demo)
    {
        using var contexte = ContexteEnMemoire();

        await Initialiseur(contexte, creer, demo).InitialiserAsync();

        Assert.Empty(contexte.Clients);
    }
}
