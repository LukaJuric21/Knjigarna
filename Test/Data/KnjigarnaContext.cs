using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Test.Models;

namespace Test.Data;

public class KnjigarnaContext : IdentityDbContext<IdentityUser>
{
    public KnjigarnaContext(
        DbContextOptions<KnjigarnaContext> options) : base(options)
    {
    }

    public DbSet<Knjiga> Knjige { get; set; }
    public DbSet<Zanr> Zanri { get; set; }

    public DbSet<PriljubljenaKnjiga> PriljubljeneKnjige { get; set; }

    public DbSet<Zelja> Zelje { get; set; }

    public DbSet<PostavkaVozicka> PostavkeVozicka { get; set; }

    public DbSet<Nakup> Nakupi { get; set; }
    public DbSet<PostavkaNakupa> PostavkeNakupa { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Nakup>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(n => n.UporabnikId);

        modelBuilder.Entity<Nakup>()
            .HasMany(n => n.Postavke)
            .WithOne()
            .HasForeignKey(p => p.NakupId);

        modelBuilder.Entity<PostavkaVozicka>()
            .HasKey(x => new { x.UporabnikId, x.KnjigaId });

        modelBuilder.Entity<PostavkaVozicka>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(x => x.UporabnikId);

        modelBuilder.Entity<PostavkaVozicka>()
            .HasOne(x => x.Knjiga)
            .WithMany()
            .HasForeignKey(x => x.KnjigaId);

        modelBuilder.Entity<Zelja>()
            .HasKey(x => new { x.UporabnikId, x.KnjigaId });

        modelBuilder.Entity<Zelja>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(x => x.UporabnikId);

        modelBuilder.Entity<Zelja>()
            .HasOne(x => x.Knjiga)
            .WithMany()
            .HasForeignKey(x => x.KnjigaId);

        modelBuilder.Entity<PriljubljenaKnjiga>()
            .HasKey(x => new { x.UporabnikId, x.KnjigaId });

        modelBuilder.Entity<PriljubljenaKnjiga>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(x => x.UporabnikId);

        modelBuilder.Entity<PriljubljenaKnjiga>()
            .HasOne(x => x.Knjiga)
            .WithMany()
            .HasForeignKey(x => x.KnjigaId);

        modelBuilder.Entity<Knjiga>()
            .HasMany(k => k.Zanri)
            .WithMany(z => z.Knjige)
            .UsingEntity(j => j.ToTable("KnjigaZanr"));
    }
}
