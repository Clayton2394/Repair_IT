using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public class ReparationsDbContext(DbContextOptions<ReparationsDbContext> options) : DbContext(options)
{
    public DbSet<Reparation> Reparations => Set<Reparation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reparation>(reparation =>
        {
            reparation.ToTable("Reparations");
            reparation.HasKey(r => r.Id);
            reparation.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20);
            reparation.Property(r => r.TypeReparation).HasConversion<string>().HasMaxLength(30);
            reparation.Property(r => r.Montant).HasPrecision(10, 2);
            reparation.Property(r => r.Description).HasMaxLength(500);
            reparation.Ignore(r => r.EstCloturee);
            reparation.HasIndex(r => r.Statut);
            reparation.HasIndex(r => r.ClientId);
        });
    }
}
