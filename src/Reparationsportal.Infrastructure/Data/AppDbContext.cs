using Microsoft.EntityFrameworkCore;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Verkstad> Verkstader => Set<Verkstad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Verkstad>(e =>
        {
            e.ToTable("Verkstader");
            e.Property(v => v.Namn).HasMaxLength(100).IsRequired();
            e.HasIndex(v => v.Namn).IsUnique();
            e.HasData(Testdata.Verkstader);
        });
    }
}
