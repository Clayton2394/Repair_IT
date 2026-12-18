using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Repositories;

public class VenteRepository(VentesDbContext contexte) : IVenteRepository
{
    public async Task<IReadOnlyList<Vente>> ListerAsync() =>
        await contexte.Ventes
            .AsNoTracking()
            .OrderByDescending(v => v.DateVente)
            .ThenByDescending(v => v.Id)
            .ToListAsync();

    public Task<Vente?> TrouverParIdAsync(int id) =>
        contexte.Ventes.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Vente> AjouterAsync(Vente vente)
    {
        contexte.Ventes.Add(vente);
        await contexte.SaveChangesAsync();
        return vente;
    }
}
