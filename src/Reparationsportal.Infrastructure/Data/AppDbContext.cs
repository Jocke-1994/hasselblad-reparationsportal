using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Anvandare, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Verkstad> Verkstader => Set<Verkstad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Verkstad>(e =>
        {
            e.ToTable("Verkstader");
            e.Property(v => v.Namn).HasMaxLength(100).IsRequired();
            e.HasIndex(v => v.Namn).IsUnique();
            e.HasData(Testdata.Verkstader);
        });

        modelBuilder.Entity<Anvandare>(e =>
        {
            e.Property(a => a.Namn).HasMaxLength(100).IsRequired();
            e.HasOne(a => a.Verkstad).WithMany().HasForeignKey(a => a.VerkstadId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
