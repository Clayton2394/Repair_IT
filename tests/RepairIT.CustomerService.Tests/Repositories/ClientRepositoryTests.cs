using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Repositories;
using static RepairIT.CustomerService.Tests.ClientFabrique;

namespace RepairIT.CustomerService.Tests.Repositories;

public class ClientRepositoryTests : IDisposable
{
    private readonly ClientsDbContext contexte = ContexteEnMemoire();
    private readonly ClientRepository repository;

    public ClientRepositoryTests()
    {
        repository = new ClientRepository(contexte);
        contexte.Clients.AddRange(
            Client(id: 1, nom: "Simon", email: "simon@exemple.fr"),
            Client(id: 2, nom: "Laurent", email: "laurent@exemple.fr"));
        contexte.SaveChanges();
        contexte.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ListerAsync_TrieParNom()
    {
        var clients = await repository.ListerAsync();

        Assert.Equal(["Laurent", "Simon"], clients.Select(c => c.Nom));
    }

    [Fact]
    public async Task TrouverParIdAsync_Inexistant_RenvoieNull()
    {
        Assert.Null(await repository.TrouverParIdAsync(99));
    }

    [Theory]
    [InlineData("simon@exemple.fr", null, true)]
    [InlineData("inconnu@exemple.fr", null, false)]
    [InlineData("simon@exemple.fr", 1, false)]
    [InlineData("simon@exemple.fr", 2, true)]
    public async Task EmailExisteAsync_IgnoreLeClientExclu(string email, int? idExclu, bool attendu)
    {
        Assert.Equal(attendu, await repository.EmailExisteAsync(email, idExclu));
    }

    [Fact]
    public async Task AjouterAsync_PersisteLeClient()
    {
        var ajoute = await repository.AjouterAsync(Client(id: 0, email: "nouveau@exemple.fr"));

        Assert.True(ajoute.Id > 0);
        Assert.NotNull(await repository.TrouverParIdAsync(ajoute.Id));
    }

    [Fact]
    public async Task MettreAJourAsync_PersisteLesModifications()
    {
        var client = (await repository.TrouverParIdAsync(1))!;
        client.Telephone = "07 00 00 00 00";

        await repository.MettreAJourAsync(client);
        contexte.ChangeTracker.Clear();

        Assert.Equal("07 00 00 00 00", (await repository.TrouverParIdAsync(1))!.Telephone);
    }

    public void Dispose() => contexte.Dispose();
}
