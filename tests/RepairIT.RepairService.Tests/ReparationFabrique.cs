using Microsoft.EntityFrameworkCore;
using Moq;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos.Reparations;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests;

/// <summary>Données et objets réutilisés par les tests des réparations.</summary>
internal static class ReparationFabrique
{
    public static readonly DateTime DateFixe = new(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);

    public static Reparation Reparation(int id = 1, StatutReparation statut = StatutReparation.EnAttente,
        bool cloturee = false, bool archivee = false, DateTime? dateDepot = null) => new()
    {
        Id = id,
        Statut = statut,
        TypeReparation = TypeReparation.ChangementSsd,
        Montant = 100m,
        DateDepot = dateDepot ?? DateFixe.AddDays(-2),
        DateCloture = cloturee ? DateFixe.AddDays(-1) : null,
        EstArchivee = archivee,
        ClientId = 1,
        OrdinateurId = 2,
        UtilisateurId = 3
    };

    public static Reparation Terminee(int id = 1) => Reparation(id, StatutReparation.Termine, cloturee: true);

    public static ReparationSaisieDto Saisie() => new()
    {
        ClientId = 4,
        OrdinateurId = 5,
        UtilisateurId = 2,
        TypeReparation = TypeReparation.ChangementEcran,
        MontantEstime = 180m,
        Description = "  Écran fissuré  "
    };

    public static TimeProvider HorlogeFixe()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(new DateTimeOffset(DateFixe));
        return horloge.Object;
    }

    /// <summary>Crée un contexte EF Core en mémoire, isolé pour chaque test.</summary>
    public static ReparationsDbContext ContexteEnMemoire() =>
        new(new DbContextOptionsBuilder<ReparationsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
