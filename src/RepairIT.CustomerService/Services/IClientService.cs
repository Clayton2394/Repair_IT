using RepairIT.Shared.Dtos.Clients;

namespace RepairIT.CustomerService.Services;

/// <summary>Règles métier de gestion des clients.</summary>
public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> ListerAsync();
    Task<ClientDto?> ObtenirAsync(int id);

    /// <exception cref="EmailDejaUtiliseException">Si l'email est déjà enregistré.</exception>
    Task<ClientDto> CreerAsync(ClientSaisieDto saisie);

    /// <returns><c>null</c> si le client n'existe pas.</returns>
    /// <exception cref="EmailDejaUtiliseException">Si l'email appartient à un autre client.</exception>
    Task<ClientDto?> ModifierAsync(int id, ClientSaisieDto saisie);

    Task<string> ExporterCsvAsync();
}
