using RepairIT.CustomerService.Repositories;
using RepairIT.Shared.Dtos.Clients;
using RepairIT.Shared.Export;

namespace RepairIT.CustomerService.Services;

public class ClientService(
    IClientRepository repository,
    TimeProvider horloge,
    ILogger<ClientService> logger) : IClientService
{
    private static readonly IReadOnlyList<CsvColonne<ClientDto>> ColonnesExport =
    [
        new("Id", c => c.Id),
        new("Nom", c => c.Nom),
        new("Prénom", c => c.Prenom),
        new("Téléphone", c => c.Telephone),
        new("Adresse postale", c => c.AdressePostale),
        new("Email", c => c.Email),
        new("Date de création", c => c.DateCreation)
    ];

    public async Task<IReadOnlyList<ClientDto>> ListerAsync()
    {
        var clients = await repository.ListerAsync();
        return clients.Select(c => c.VersDto()).ToList();
    }

    public async Task<ClientDto?> ObtenirAsync(int id)
    {
        var client = await repository.TrouverParIdAsync(id);
        return client?.VersDto();
    }

    public async Task<ClientDto> CreerAsync(ClientSaisieDto saisie)
    {
        var client = saisie.VersEntite(horloge.GetUtcNow().UtcDateTime);
        await VerifierEmailDisponibleAsync(client.Email);

        await repository.AjouterAsync(client);
        logger.LogInformation("Client {Id} créé.", client.Id);
        return client.VersDto();
    }

    public async Task<ClientDto?> ModifierAsync(int id, ClientSaisieDto saisie)
    {
        var client = await repository.TrouverParIdAsync(id);
        if (client is null)
        {
            logger.LogWarning("Modification impossible : client {Id} introuvable.", id);
            return null;
        }

        await VerifierEmailDisponibleAsync(ClientMapper.NormaliserEmail(saisie.Email), id);

        saisie.AppliquerA(client);
        await repository.MettreAJourAsync(client);
        logger.LogInformation("Client {Id} modifié.", id);
        return client.VersDto();
    }

    public async Task<string> ExporterCsvAsync()
    {
        var clients = await ListerAsync();
        logger.LogInformation("Export CSV des clients ({Nombre} lignes).", clients.Count);
        return CsvExporter.Exporter(clients, ColonnesExport);
    }

    /// <exception cref="EmailDejaUtiliseException">Si un autre client utilise déjà cet email.</exception>
    private async Task VerifierEmailDisponibleAsync(string email, int? idClient = null)
    {
        if (await repository.EmailExisteAsync(email, idClient))
        {
            logger.LogWarning("Enregistrement refusé : l'email {Email} est déjà utilisé.", email);
            throw new EmailDejaUtiliseException(email);
        }
    }
}
