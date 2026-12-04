using AkilliLiman.Core.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Veri;

public class LimanDbContext : DbContext
{
    /// <summary>Uygulama açılışında appsettings.json'dan atanır.</summary>
    public static string BaglantiCumlesi { get; set; } =
        "Server=.;Database=AkilliLimanDb;Trusted_Connection=True;TrustServerCertificate=True";

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Gemi> Gemiler => Set<Gemi>();
    public DbSet<Rihtim> Rihtimlar => Set<Rihtim>();
    public DbSet<GemiZiyareti> GemiZiyaretleri => Set<GemiZiyareti>();
    public DbSet<Konteyner> Konteynerler => Set<Konteyner>();
    public DbSet<Hareket> Hareketler => Set<Hareket>();
    public DbSet<Uyari> Uyarilar => Set<Uyari>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(BaglantiCumlesi);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Konteyner>(e =>
        {
            e.HasIndex(k => k.KonteynerNo).IsUnique();
            e.HasIndex(k => new { k.Blok, k.Bay, k.Sira, k.Kat });
            e.HasOne(k => k.Musteri).WithMany(m => m.Konteynerler)
                .HasForeignKey(k => k.MusteriId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne(k => k.GelisZiyareti).WithMany(z => z.GelenKonteynerler)
                .HasForeignKey(k => k.GelisZiyaretiId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne(k => k.GidisZiyareti).WithMany(z => z.GidenKonteynerler)
                .HasForeignKey(k => k.GidisZiyaretiId).OnDelete(DeleteBehavior.ClientSetNull);
        });

        mb.Entity<GemiZiyareti>(e =>
        {
            e.HasOne(z => z.Gemi).WithMany(g => g.Ziyaretler)
                .HasForeignKey(z => z.GemiId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(z => z.Rihtim).WithMany(r => r.Ziyaretler)
                .HasForeignKey(z => z.RihtimId).OnDelete(DeleteBehavior.ClientSetNull);
        });

        mb.Entity<Hareket>(e =>
        {
            e.HasOne(h => h.Konteyner).WithMany(k => k.Hareketler)
                .HasForeignKey(h => h.KonteynerId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(h => h.Tarih);
        });

        mb.Entity<Uyari>(e =>
        {
            e.HasOne(u => u.Konteyner).WithMany()
                .HasForeignKey(u => u.KonteynerId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne(u => u.GemiZiyareti).WithMany()
                .HasForeignKey(u => u.GemiZiyaretiId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasIndex(u => new { u.Anahtar, u.CozulduMu });
        });

        mb.Entity<Rihtim>().HasIndex(r => r.Kod).IsUnique();
    }
}
