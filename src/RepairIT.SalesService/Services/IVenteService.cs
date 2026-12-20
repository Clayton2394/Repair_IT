using RepairIT.Shared.Dtos.Ventes;

namespace RepairIT.SalesService.Services;

/// <summary>Règles métier des ventes : enregistrement, historique et export.</summary>
public interface IVenteService
{
    /// <summary>Historique des ventes (de la plus récente à la plus ancienne), filtré selon les critères fournis.</summary>
    Task<IReadOnlyList<VenteDto>> ListerAsync(FiltreVentesDto filtre);

    Task<VenteDto?> ObtenirAsync(int id);

    /// <exception cref="VenteRefuseeException">Si la quantité dépasse le maximum autorisé par la configuration.</exception>
    Task<VenteDto> EnregistrerAsync(VenteSaisieDto saisie);

    /// <summary>Export CSV de l'historique, avec les mêmes critères que <see cref="ListerAsync"/>.</summary>
    Task<string> ExporterCsvAsync(FiltreVentesDto filtre);
}
