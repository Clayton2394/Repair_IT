using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

/// <summary>Crée la base et insère les clients de démonstration au démarrage du service.</summary>
public class ClientsDbInitializer(
    ClientsDbContext contexte,
    IOptions<BaseDeDonneesOptions> options,
    ILogger<ClientsDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        if (!options.Value.CreerAuDemarrage)
        {
            logger.LogInformation("Initialisation de la base désactivée par configuration.");
            return;
        }

        await contexte.Database.EnsureCreatedAsync();
        logger.LogInformation("Base de données des clients prête.");

        if (options.Value.InjecterDonneesDeDemo && !await contexte.Clients.AnyAsync())
        {
            contexte.Clients.AddRange(CreerClientsDeDemo(DateTime.UtcNow));
            await contexte.SaveChangesAsync();
            logger.LogInformation("Clients de démonstration insérés.");
        }
    }

    public static IReadOnlyList<Client> CreerClientsDeDemo(DateTime dateCreation) =>
    [
        Nouveau("Dubois", "Camille", "06 12 34 56 78", "12 rue de la Paix, 75002 Paris", "camille.dubois@exemple.fr", dateCreation),
        Nouveau("Moreau", "Julien", "06 23 45 67 89", "8 avenue Jean Jaurès, 69007 Lyon", "julien.moreau@exemple.fr", dateCreation),
        Nouveau("Laurent", "Sarah", "07 34 56 78 90", "25 boulevard Victor Hugo, 06000 Nice", "sarah.laurent@exemple.fr", dateCreation),
        Nouveau("Simon", "Thomas", "06 45 67 89 01", "3 place du Capitole, 31000 Toulouse", "thomas.simon@exemple.fr", dateCreation),
        Nouveau("Michel", "Léa", "07 56 78 90 12", "47 rue Nationale, 59000 Lille", "lea.michel@exemple.fr", dateCreation)
    ];

    private static Client Nouveau(string nom, string prenom, string telephone, string adresse, string email,
        DateTime dateCreation) => new()
    {
        Nom = nom,
        Prenom = prenom,
        Telephone = telephone,
        AdressePostale = adresse,
        Email = email,
        DateCreation = dateCreation
    };
}
