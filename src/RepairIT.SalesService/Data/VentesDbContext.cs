using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

public class VentesDbContext(DbContextOptions<VentesDbContext> options) : DbContext(options)
{
    public DbSet<Vente> Ventes => Set<Vente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vente>(vente =>
        {
            vente.ToTable("Ventes");
            vente.HasKey(v => v.Id);
            vente.Property(v => v.Marque).IsRequired().HasMaxLength(50);
            vente.Property(v => v.Modele).IsRequired().HasMaxLength(100);
            vente.Property(v => v.PrixUnitaire).HasPrecision(10, 2);
            vente.Property(v => v.Montant).HasPrecision(12, 2);
            vente.HasIndex(v => v.DateVente);
            vente.HasIndex(v => v.ClientId);
            vente.HasIndex(v => v.OrdinateurId);
        });
    }
}
