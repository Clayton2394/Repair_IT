using Microsoft.EntityFrameworkCore;
using Moq;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Dtos.Clients;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Tests;

/// <summary>Données et objets réutilisés par les tests des clients.</summary>
internal static class ClientFabrique
{
    public static readonly DateTime DateFixe = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    public static Client Client(int id = 1, string nom = "Dubois", string email = "camille@exemple.fr") => new()
    {
        Id = id,
        Nom = nom,
        Prenom = "Camille",
        Telephone = "06 12 34 56 78",
        AdressePostale = "12 rue de la Paix, 75002 Paris",
        Email = email,
        DateCreation = DateFixe
    };

    public static ClientSaisieDto Saisie(string email = "  Julien.Moreau@Exemple.fr ") => new()
    {
        Nom = " Moreau ",
        Prenom = " Julien",
        Telephone = " 06 23 45 67 89 ",
        AdressePostale = " 8 avenue Jean Jaurès, 69007 Lyon ",
        Email = email
    };

    public static TimeProvider HorlogeFixe()
    {
        var horloge = new Mock<TimeProvider>();
        horloge.Setup(h => h.GetUtcNow()).Returns(new DateTimeOffset(DateFixe));
        return horloge.Object;
    }

    /// <summary>Crée un contexte EF Core en mémoire, isolé pour chaque test.</summary>
    public static ClientsDbContext ContexteEnMemoire() =>
        new(new DbContextOptionsBuilder<ClientsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
