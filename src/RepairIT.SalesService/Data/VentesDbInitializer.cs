using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

/// <summary>Crée la base et insère les ventes de démonstration au démarrage du service.</summary>
public class VentesDbInitializer(
    VentesDbContext contexte,
    IOptions<BaseDeDonneesOptions> options,
    ILogger<VentesDbInitializer> logger)
{
    /// <summary>Ordinateurs de démo du catalogue (Id, marque, modèle, prix), pour des ventes cohérentes.</summary>
    private static readonly (int Id, string Marque, string Modele, decimal Prix)[] Catalogue =
    [
        (1, "Dell", "XPS 13 9340", 1499m),
        (2, "Apple", "MacBook Air M3", 1399m),
        (3, "Lenovo", "ThinkPad T14 Gen 4", 1249m),
        (4, "HP", "EliteBook 840 G8", 549m),
        (5, "Asus", "ROG Strix G16", 2199m),
        (6, "Acer", "Aspire 5", 299m)
    ];

    /// <summary>Ventes de démo : il y a combien de jours, ordinateur, quantité, client, vendeur.</summary>
    private static readonly (int JoursAvant, int OrdinateurId, int Quantite, int ClientId, int UtilisateurId)[] Historique =
    [
        (2, 2, 1, 1, 2), (5, 4, 2, 3, 3), (9, 1, 1, 2, 2), (14, 6, 1, 4, 4),
        (21, 2, 1, 5, 2), (27, 4, 1, 1, 5), (33, 3, 1, 2, 3), (38, 2, 2, 3, 2),
        (45, 6, 2, 5, 4), (52, 1, 1, 4, 2), (58, 4, 1, 2, 5), (66, 5, 1, 1, 3),
        (73, 2, 1, 4, 2), (80, 4, 3, 5, 4), (88, 6, 1, 3, 5), (95, 1, 2, 1, 2),
        (103, 3, 1, 5, 3), (110, 2, 1, 2, 4), (118, 4, 1, 4, 2), (126, 6, 1, 1, 5),
        (134, 1, 1, 3, 3), (142, 2, 1, 5, 2), (151, 4, 2, 2, 4), (163, 5, 1, 4, 2)
    ];

    public async Task InitialiserAsync()
    {
        if (!options.Value.CreerAuDemarrage)
        {
            logger.LogInformation("Initialisation de la base désactivée par configuration.");
            return;
        }

        await contexte.Database.EnsureCreatedAsync();
        logger.LogInformation("Base de données des ventes prête.");

        if (options.Value.InjecterDonneesDeDemo && !await contexte.Ventes.AnyAsync())
        {
            contexte.Ventes.AddRange(CreerVentesDeDemo(DateTime.UtcNow));
            await contexte.SaveChangesAsync();
            logger.LogInformation("Ventes de démonstration insérées.");
        }
    }

    /// <summary>
    /// 24 ventes réparties sur les 6 derniers mois, rattachées aux données de démo des autres services
    /// (clients 1 à 5, ordinateurs 1 à 6, gestionnaires 2 à 5), pour alimenter l'historique et les statistiques.
    /// </summary>
    public static IReadOnlyList<Vente> CreerVentesDeDemo(DateTime maintenant) =>
        Historique.Select(v =>
        {
            var ordinateur = Catalogue.Single(o => o.Id == v.OrdinateurId);
            return new Vente
            {
                DateVente = maintenant.AddDays(-v.JoursAvant),
                ClientId = v.ClientId,
                UtilisateurId = v.UtilisateurId,
                OrdinateurId = ordinateur.Id,
                Marque = ordinateur.Marque,
                Modele = ordinateur.Modele,
                Quantite = v.Quantite,
                PrixUnitaire = ordinateur.Prix,
                Montant = v.Quantite * ordinateur.Prix
            };
        }).ToList();
}
