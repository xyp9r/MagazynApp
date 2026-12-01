using Magazyn.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazyn.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Material> Materials => Set<Material>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>(m =>
        {
            m.Property(x => x.Name).IsRequired().HasMaxLength(100);
            m.Property(x => x.Unit).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Order>(o =>
        {
            // Status zapisujemy jako tekst ("Nowe", "Zrealizowane", "Anulowane").
            o.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            // Nie można usunąć materiału, który ma zamówienia (endpoint zwróci 409).
            o.HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
