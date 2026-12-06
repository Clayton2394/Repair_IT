using RepairIT.RepairService.Repositories;
using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Export;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

public class ReparationService(
    IReparationRepository repository,
    TimeProvider horloge,
    ILogger<ReparationService> logger) : IReparationService
{
    private static readonly IReadOnlyList<CsvColonne<ReparationDto>> ColonnesExport =
    [
        new("Id", r => r.Id),
        new("Date de dépôt", r => r.DateDepot),
        new("Date de clôture", r => r.DateCloture),
        new("Type", r => r.TypeReparation),
        new("Statut", r => r.Statut),
        new("Montant (€)", r => r.Montant),
        new("Client", r => r.ClientId),
        new("Ordinateur", r => r.OrdinateurId),
        new("Utilisateur", r => r.UtilisateurId),
        new("Archivée", r => r.EstArchivee ? "Oui" : "Non")
    ];

    private DateTime Maintenant => horloge.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<ReparationDto>> ListerAsync(StatutReparation? statut = null, bool inclureArchivees = false)
    {
        var reparations = await repository.ListerAsync(statut, inclureArchivees);
        return reparations.Select(r => r.VersDto()).ToList();
    }

    public async Task<ReparationDto?> ObtenirAsync(int id)
    {
        var reparation = await repository.TrouverParIdAsync(id);
        return reparation?.VersDto();
    }

    public async Task<ReparationDto> EnregistrerAsync(ReparationSaisieDto saisie)
    {
        var reparation = saisie.VersEntite(Maintenant);
        await repository.AjouterAsync(reparation);
        logger.LogInformation("Réparation {Id} ({Type}) enregistrée pour le client {ClientId}.",
            reparation.Id, reparation.TypeReparation, reparation.ClientId);
        return reparation.VersDto();
    }

    public Task<ReparationDto?> ChangerStatutAsync(int id, StatutReparation statut) =>
        ModifierAsync(id, $"statut {statut}", reparation =>
        {
            ReglesReparation.VerifierChangementStatut(reparation, statut);
            reparation.Statut = statut;
        });

    public Task<ReparationDto?> CloturerAsync(int id, decimal montantFinal) =>
        ModifierAsync(id, $"clôture à {montantFinal} €", reparation =>
        {
            ReglesReparation.VerifierCloture(reparation);
            reparation.Statut = StatutReparation.Termine;
            reparation.Montant = montantFinal;
            reparation.DateCloture = Maintenant;
        });

    public Task<ReparationDto?> ArchiverAsync(int id) =>
        ModifierAsync(id, "archivage", reparation =>
        {
            ReglesReparation.VerifierArchivage(reparation);
            reparation.EstArchivee = true;
        });

    public async Task<string> ExporterCsvAsync()
    {
        var reparations = await ListerAsync(inclureArchivees: true);
        logger.LogInformation("Export CSV des réparations ({Nombre} lignes).", reparations.Count);
        return CsvExporter.Exporter(reparations, ColonnesExport);
    }

    /// <summary>Charge une réparation, applique une modification (règles comprises) et la sauvegarde.</summary>
    private async Task<ReparationDto?> ModifierAsync(int id, string action, Action<Reparation> modification)
    {
        var reparation = await repository.TrouverParIdAsync(id);
        if (reparation is null)
        {
            logger.LogWarning("Réparation {Id} introuvable ({Action}).", id, action);
            return null;
        }

        try
        {
            modification(reparation);
        }
        catch (RegleMetierException exception)
        {
            logger.LogWarning("Réparation {Id} : {Action} refusé(e). {Raison}", id, action, exception.Message);
            throw;
        }

        await repository.MettreAJourAsync(reparation);
        logger.LogInformation("Réparation {Id} : {Action}.", id, action);
        return reparation.VersDto();
    }
}
