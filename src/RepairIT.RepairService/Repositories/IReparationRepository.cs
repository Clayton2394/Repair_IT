using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Repositories;

/// <summary>Accès aux données des réparations.</summary>
public interface IReparationRepository
{
    Task<IReadOnlyList<Reparation>> ListerAsync(StatutReparation? statut = null, bool inclureArchivees = false);
    Task<Reparation?> TrouverParIdAsync(int id);
    Task<Reparation> AjouterAsync(Reparation reparation);
    Task MettreAJourAsync(Reparation reparation);
}
