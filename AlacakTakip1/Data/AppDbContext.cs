using AlacakTakip1.Models;
using Microsoft.EntityFrameworkCore;

namespace AlacakTakip1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Musteri> Musteriler => Set<Musteri>();
        public DbSet<Alacak> Alacaklar => Set<Alacak>();
        public DbSet<Tahsilat> Tahsilatlar => Set<Tahsilat>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Musteri>(e =>
            {
                e.Property(m => m.AdSoyad).HasMaxLength(150).IsRequired();
                e.Property(m => m.Telefon).HasMaxLength(20);
                e.Property(m => m.Eposta).HasMaxLength(150);
                e.Property(m => m.Adres).HasMaxLength(250);
                e.HasIndex(m => m.AdSoyad);
            });

            modelBuilder.Entity<Alacak>(e =>
            {
                e.Property(a => a.Aciklama).HasMaxLength(250).IsRequired();
                e.Property(a => a.Tutar).HasPrecision(18, 2);
                e.HasOne(a => a.Musteri)
                 .WithMany(m => m.Alacaklar)
                 .HasForeignKey(a => a.MusteriId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(a => a.VadeTarihi);
            });

            modelBuilder.Entity<Tahsilat>(e =>
            {
                e.Property(t => t.Tutar).HasPrecision(18, 2);
                e.Property(t => t.Aciklama).HasMaxLength(250);
                e.HasOne(t => t.Alacak)
                 .WithMany(a => a.Tahsilatlar)
                 .HasForeignKey(t => t.AlacakId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
