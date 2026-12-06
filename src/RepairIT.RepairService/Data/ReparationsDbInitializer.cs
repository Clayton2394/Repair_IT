using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

/// <summary>Crée la base et insère les réparations de démonstration au démarrage du service.</summary>
public class ReparationsDbInitializer(
    ReparationsDbContext contexte,
    IOptions<BaseDeDonneesOptions> options,
    ILogger<ReparationsDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        if (!options.Value.CreerAuDemarrage)
        {
            logger.LogInformation("Initialisation de la base désactivée par configuration.");
            return;
        }

        await contexte.Database.EnsureCreatedAsync();
        logger.LogInformation("Base de données des réparations prête.");

        if (options.Value.InjecterDonneesDeDemo && !await contexte.Reparations.AnyAsync())
        {
            contexte.Reparations.AddRange(CreerReparationsDeDemo(DateTime.UtcNow));
            await contexte.SaveChangesAsync();
            logger.LogInformation("Réparations de démonstration insérées.");
        }
    }

    /// <summary>Une réparation par étape du cycle de vie, rattachées aux données de démo des autres services.</summary>
    public static IReadOnlyList<Reparation> CreerReparationsDeDemo(DateTime maintenant) =>
    [
        Nouvelle(TypeReparation.Diagnostic, StatutReparation.EnAttente, 39m, clientId: 1, ordinateurId: 1, maintenant.AddDays(-1)),
        Nouvelle(TypeReparation.ChangementEcran, StatutReparation.Diagnostic, 189m, clientId: 2, ordinateurId: 4, maintenant.AddDays(-2)),
        Nouvelle(TypeReparation.SuppressionVirus, StatutReparation.EnCours, 59m, clientId: 3, ordinateurId: 6, maintenant.AddDays(-3)),
        Cloturee(TypeReparation.ChangementSsd, StatutReparation.Termine, 129m, clientId: 1, ordinateurId: 2, maintenant.AddDays(-6), maintenant.AddDays(-1)),
        Cloturee(TypeReparation.ChangementBatterie, StatutReparation.Livre, 99m, clientId: 2, ordinateurId: 3, maintenant.AddDays(-10), maintenant.AddDays(-7)),
        Nouvelle(TypeReparation.RecuperationDonnees, StatutReparation.Annule, 0m, clientId: 3, ordinateurId: 5, maintenant.AddDays(-4))
    ];

    private static Reparation Nouvelle(TypeReparation type, StatutReparation statut, decimal montant,
        int clientId, int ordinateurId, DateTime dateDepot) => new()
    {
        TypeReparation = type,
        Statut = statut,
        Montant = montant,
        ClientId = clientId,
        OrdinateurId = ordinateurId,
        UtilisateurId = 2,
        DateDepot = dateDepot,
        Description = $"Réparation de démonstration : {type}."
    };

    private static Reparation Cloturee(TypeReparation type, StatutReparation statut, decimal montant,
        int clientId, int ordinateurId, DateTime dateDepot, DateTime dateCloture)
    {
        var reparation = Nouvelle(type, statut, montant, clientId, ordinateurId, dateDepot);
        reparation.DateCloture = dateCloture;
        return reparation;
    }
}
