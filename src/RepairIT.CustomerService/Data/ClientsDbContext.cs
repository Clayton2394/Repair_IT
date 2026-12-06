using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

public class ClientsDbContext(DbContextOptions<ClientsDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(client =>
        {
            client.ToTable("Clients");
            client.HasKey(c => c.Id);
            client.Property(c => c.Nom).IsRequired().HasMaxLength(50);
            client.Property(c => c.Prenom).IsRequired().HasMaxLength(50);
            client.Property(c => c.Telephone).IsRequired().HasMaxLength(20);
            client.Property(c => c.AdressePostale).IsRequired().HasMaxLength(200);
            client.Property(c => c.Email).IsRequired().HasMaxLength(100);
            client.HasIndex(c => c.Email).IsUnique();
        });
    }
}
