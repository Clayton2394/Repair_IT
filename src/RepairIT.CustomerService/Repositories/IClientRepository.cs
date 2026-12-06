using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Repositories;

/// <summary>Accès aux données des clients.</summary>
public interface IClientRepository
{
    Task<IReadOnlyList<Client>> ListerAsync();
    Task<Client?> TrouverParIdAsync(int id);

    /// <summary>Indique si l'email est déjà utilisé par un autre client que <paramref name="idExclu"/>.</summary>
    Task<bool> EmailExisteAsync(string email, int? idExclu = null);

    Task<Client> AjouterAsync(Client client);
    Task MettreAJourAsync(Client client);
}
