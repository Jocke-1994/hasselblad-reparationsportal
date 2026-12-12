using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Anvandare, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Verkstad> Verkstader => Set<Verkstad>();
    public DbSet<Arende> Arenden => Set<Arende>();
    public DbSet<Statushandelse> Statushandelser => Set<Statushandelse>();
    public DbSet<Offert> Offerter => Set<Offert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Verkstad>(e =>
        {
            e.ToTable("Verkstader");
            e.Property(v => v.Namn).HasMaxLength(100).IsRequired();
            e.Property(v => v.Adress).HasMaxLength(200).IsRequired();
            e.HasIndex(v => v.Namn).IsUnique();
            e.HasData(Testdata.Verkstader);
        });

        modelBuilder.Entity<Anvandare>(e =>
        {
            e.Property(a => a.Namn).HasMaxLength(100).IsRequired();
            e.HasOne(a => a.Verkstad).WithMany().HasForeignKey(a => a.VerkstadId).OnDelete(DeleteBehavior.Restrict);
        });

        // SQLite kan inte sortera på DateTimeOffset, så tiderna sparas som tal (UTC-ticks).
        // Det behövs när ärenden sorteras på tid (US-1.2, US-2.5).
        var tidSomTal = new DateTimeOffsetToBinaryConverter();

        modelBuilder.Entity<Arende>(e =>
        {
            e.ToTable("Arenden");
            // Id:t skapas i domänen (Arende.Anmal). Utan det här tror EF att ett ärende med id redan finns.
            e.Property(a => a.Id).ValueGeneratedNever();
            e.Ignore(a => a.Arendenummer);
            // Unikt nummer per år. Om två anmälningar får samma nummer samtidigt stoppar databasen den ena.
            e.HasIndex(a => new { a.Ar, a.Lopnummer }).IsUnique();
            e.HasIndex(a => a.KundId);
            e.Property(a => a.Modell).HasMaxLength(50).IsRequired();
            e.Property(a => a.Serienummer).HasMaxLength(50).IsRequired();
            e.Property(a => a.Felbeskrivning).HasMaxLength(2000).IsRequired();
            e.Property(a => a.Felorsak).HasMaxLength(2000);
            e.Ignore(a => a.AdressAttSkickaTill);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(a => a.Skapad).HasConversion(tidSomTal);
            e.HasOne<Anvandare>().WithMany().HasForeignKey(a => a.KundId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Verkstad).WithMany().HasForeignKey(a => a.VerkstadId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(a => a.Historik).WithOne().HasForeignKey(h => h.ArendeId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(a => a.Historik).HasField("_historik");
        });

        modelBuilder.Entity<Statushandelse>(e =>
        {
            e.ToTable("Statushandelser");
            // Id:t skapas i domänen när status byts. Annars tror EF att en ny rad med id redan finns och gör UPDATE.
            e.Property(h => h.Id).ValueGeneratedNever();
            e.Property(h => h.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(h => h.Kommentar).HasMaxLength(1000);
            e.Property(h => h.Tid).HasConversion(tidSomTal);
            e.HasOne<Anvandare>().WithMany().HasForeignKey(h => h.AndradAv).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Offert>(e =>
        {
            e.ToTable("Offerter");
            e.Property(o => o.Id).ValueGeneratedNever(); // skapas i domänen, som historiken
            e.Property(o => o.Atgard).HasMaxLength(2000).IsRequired();
            e.Property(o => o.Svar).HasConversion<string>().HasMaxLength(20);
            e.Property(o => o.Skickad).HasConversion(tidSomTal);
            e.Property(o => o.Besvarad).HasConversion(tidSomTal);
        });

        // Högst en offert per ärende: det unika indexet på ArendeId stoppar en andra även om två sparar samtidigt.
        modelBuilder.Entity<Arende>()
            .HasOne(a => a.Offert).WithOne().HasForeignKey<Offert>(o => o.ArendeId).OnDelete(DeleteBehavior.Cascade);
    }
}
