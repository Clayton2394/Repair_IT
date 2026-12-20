using Microsoft.Extensions.Options;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Repositories;
using RepairIT.Shared.Dtos.Ventes;
using RepairIT.Shared.Export;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public class VenteService(
    IVenteRepository repository,
    TimeProvider horloge,
    IOptions<VentesOptions> options,
    ILogger<VenteService> logger) : IVenteService
{
    private static readonly IReadOnlyList<CsvColonne<VenteDto>> ColonnesExport =
    [
        new("Id", v => v.Id),
        new("Date de vente", v => v.DateVente),
        new("Client", v => v.ClientId),
        new("Vendeur", v => v.UtilisateurId),
        new("Ordinateur", v => v.OrdinateurId),
        new("Marque", v => v.Marque),
        new("Modèle", v => v.Modele),
        new("Quantité", v => v.Quantite),
        new("Prix unitaire", v => v.PrixUnitaire),
        new("Montant", v => v.Montant)
    ];

    public async Task<IReadOnlyList<VenteDto>> ListerAsync(FiltreVentesDto filtre)
    {
        var ventes = await repository.ListerAsync();
        return Filtrer(ventes, filtre).Select(v => v.VersDto()).ToList();
    }

    public async Task<VenteDto?> ObtenirAsync(int id)
    {
        var vente = await repository.TrouverParIdAsync(id);
        return vente?.VersDto();
    }

    public async Task<VenteDto> EnregistrerAsync(VenteSaisieDto saisie)
    {
        var quantiteMaximale = options.Value.QuantiteMaximaleParVente;
        if (saisie.Quantite > quantiteMaximale)
        {
            logger.LogWarning("Vente refusée : quantité {Quantite} supérieure au maximum {Maximum}.",
                saisie.Quantite, quantiteMaximale);
            throw new VenteRefuseeException(
                $"La quantité ({saisie.Quantite}) dépasse le maximum autorisé par vente ({quantiteMaximale}).");
        }

        var vente = saisie.VersEntite(horloge.GetUtcNow().UtcDateTime);
        await repository.AjouterAsync(vente);
        logger.LogInformation("Vente {Id} enregistrée : {Quantite} x {Marque} {Modele} pour le client {ClientId} ({Montant} €).",
            vente.Id, vente.Quantite, vente.Marque, vente.Modele, vente.ClientId, vente.Montant);
        return vente.VersDto();
    }

    public async Task<string> ExporterCsvAsync(FiltreVentesDto filtre)
    {
        var ventes = await ListerAsync(filtre);
        logger.LogInformation("Export CSV de l'historique des ventes ({Nombre} lignes).", ventes.Count);
        return CsvExporter.Exporter(ventes, ColonnesExport);
    }

    /// <summary>Applique en LINQ les critères renseignés ; un critère absent ne filtre pas.</summary>
    private static IEnumerable<Vente> Filtrer(IEnumerable<Vente> ventes, FiltreVentesDto filtre) =>
        ventes
            .Where(v => filtre.Debut is null || DateOnly.FromDateTime(v.DateVente) >= filtre.Debut)
            .Where(v => filtre.Fin is null || DateOnly.FromDateTime(v.DateVente) <= filtre.Fin)
            .Where(v => filtre.ClientId is null || v.ClientId == filtre.ClientId)
            .Where(v => filtre.UtilisateurId is null || v.UtilisateurId == filtre.UtilisateurId)
            .Where(v => filtre.OrdinateurId is null || v.OrdinateurId == filtre.OrdinateurId);
}
