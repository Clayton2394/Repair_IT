using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Repositories;

public class ClientRepository(ClientsDbContext contexte) : IClientRepository
{
    public async Task<IReadOnlyList<Client>> ListerAsync() =>
        await contexte.Clients
            .AsNoTracking()
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .ToListAsync();

    public Task<Client?> TrouverParIdAsync(int id) =>
        contexte.Clients.FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> EmailExisteAsync(string email, int? idExclu = null) =>
        contexte.Clients.AnyAsync(c => c.Email == email && c.Id != idExclu);

    public async Task<Client> AjouterAsync(Client client)
    {
        contexte.Clients.Add(client);
        await contexte.SaveChangesAsync();
        return client;
    }

    public async Task MettreAJourAsync(Client client)
    {
        contexte.Clients.Update(client);
        await contexte.SaveChangesAsync();
    }
}
