using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;

namespace RepairIT.RepairService.Services;

/// <summary>
/// Gestion des réparations. Les méthodes de modification renvoient <c>null</c> si la réparation
/// n'existe pas, et lèvent une <see cref="RegleMetierException"/> si une règle métier l'interdit.
/// </summary>
public interface IReparationService
{
    Task<IReadOnlyList<ReparationDto>> ListerAsync(StatutReparation? statut = null, bool inclureArchivees = false);
    Task<ReparationDto?> ObtenirAsync(int id);
    Task<ReparationDto> EnregistrerAsync(ReparationSaisieDto saisie);
    Task<ReparationDto?> ChangerStatutAsync(int id, StatutReparation statut);
    Task<ReparationDto?> CloturerAsync(int id, decimal montantFinal);
    Task<ReparationDto?> ArchiverAsync(int id);
    Task<string> ExporterCsvAsync();
}
