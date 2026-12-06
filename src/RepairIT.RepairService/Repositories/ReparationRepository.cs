using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Repositories;

public class ReparationRepository(ReparationsDbContext contexte) : IReparationRepository
{
    public async Task<IReadOnlyList<Reparation>> ListerAsync(StatutReparation? statut = null, bool inclureArchivees = false)
    {
        var requete = contexte.Reparations.AsNoTracking();

        if (!inclureArchivees)
        {
            requete = requete.Where(r => !r.EstArchivee);
        }

        if (statut is not null)
        {
            requete = requete.Where(r => r.Statut == statut);
        }

        return await requete.OrderByDescending(r => r.DateDepot).ToListAsync();
    }

    public Task<Reparation?> TrouverParIdAsync(int id) =>
        contexte.Reparations.FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Reparation> AjouterAsync(Reparation reparation)
    {
        contexte.Reparations.Add(reparation);
        await contexte.SaveChangesAsync();
        return reparation;
    }

    public async Task MettreAJourAsync(Reparation reparation)
    {
        contexte.Reparations.Update(reparation);
        await contexte.SaveChangesAsync();
    }
}
