using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Repositories;

/// <summary>
/// Accès aux données des ventes, commun aux ventes et aux statistiques.
/// Les filtres et regroupements propres à chaque fonctionnalité sont faits en LINQ dans les services.
/// </summary>
public interface IVenteRepository
{
    /// <summary>Toutes les ventes, de la plus récente à la plus ancienne.</summary>
    Task<IReadOnlyList<Vente>> ListerAsync();

    Task<Vente?> TrouverParIdAsync(int id);
    Task<Vente> AjouterAsync(Vente vente);
}
