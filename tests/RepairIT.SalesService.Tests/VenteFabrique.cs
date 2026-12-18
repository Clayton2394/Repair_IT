using Microsoft.EntityFrameworkCore;
using Moq;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests;

/// <summary>Données et objets réutilisés par les tests des ventes et des statistiques.</summary>
internal static class VenteFabrique
{
    public static readonly DateTime DateFixe = new(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc);

    public static Vente Vente(int id = 1, int ordinateurId = 2, int quantite = 1, decimal prixUnitaire = 1399m,
        int clientId = 1, int utilisateurId = 2, DateTime? dateVente = null) => new()
    {
        Id = id,
        DateVente = dateVente ?? DateFixe,
        ClientId = clientId,
        UtilisateurId = utilisateurId,
        OrdinateurId = ordinateurId,
        Marque = "Apple",
        Modele = "MacBook Air M3",
        Quantite = quantite,
        PrixUnitaire = prixUnitaire,
        Montant = quantite * prixUnitaire
    };

    public static TimeProvider HorlogeFixe()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(new DateTimeOffset(DateFixe));
        return horloge.Object;
    }

    /// <summary>Crée un contexte EF Core en mémoire, isolé pour chaque test.</summary>
    public static VentesDbContext ContexteEnMemoire() =>
        new(new DbContextOptionsBuilder<VentesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
