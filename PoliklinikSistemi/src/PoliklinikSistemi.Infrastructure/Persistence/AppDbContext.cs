using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure.Identity;

namespace PoliklinikSistemi.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Uzmanlik> Uzmanliklar => Set<Uzmanlik>();
    public DbSet<Doktor> Doktorlar => Set<Doktor>();
    public DbSet<MüsaitlikSlot> MüsaitlikSlotlari => Set<MüsaitlikSlot>();
    public DbSet<Hasta> Hastalar => Set<Hasta>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<DoktorIzin> DoktorIzinleri => Set<DoktorIzin>();
    public DbSet<ChatbotKonusma> ChatbotKonusmalari => Set<ChatbotKonusma>();
    public DbSet<ChatbotMesaj> ChatbotMesajlari => Set<ChatbotMesaj>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Uzmanlik
        builder.Entity<Uzmanlik>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).IsRequired().HasMaxLength(100);
            e.Property(x => x.Aciklama).HasMaxLength(500);
        });

        // Doktor
        builder.Entity<Doktor>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Ad).IsRequired().HasMaxLength(100);
            e.Property(x => x.Soyad).IsRequired().HasMaxLength(100);
            e.HasOne(x => x.Uzmanlik)
                .WithMany(u => u.Doktorlar)
                .HasForeignKey(x => x.UzmanlikId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // MüsaitlikSlot
        builder.Entity<MüsaitlikSlot>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Doktor)
                .WithMany(d => d.MüsaitlikSlotlari)
                .HasForeignKey(x => x.DoktorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Hasta
        builder.Entity<Hasta>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(450);
            e.Property(x => x.Ad).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(256);
        });

        // Randevu
        builder.Entity<Randevu>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Hasta)
                .WithMany(h => h.Randevular)
                .HasForeignKey(x => x.HastaId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Doktor)
                .WithMany(d => d.Randevular)
                .HasForeignKey(x => x.DoktorId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Uzmanlik)
                .WithMany(u => u.Randevular)
                .HasForeignKey(x => x.UzmanlikId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.DoktorId, x.RandevuTarihi, x.RandevuSaati })
                .IsUnique();
        });

        // ChatbotKonusma
        builder.Entity<ChatbotKonusma>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Hasta)
                .WithMany(h => h.Konusmalar)
                .HasForeignKey(x => x.HastaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ChatbotMesaj
        builder.Entity<ChatbotMesaj>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Konusma)
                .WithMany(k => k.Mesajlar)
                .HasForeignKey(x => x.KonusmaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // DoktorIzin
        builder.Entity<DoktorIzin>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Doktor)
                .WithMany(d => d.Izinler)
                .HasForeignKey(x => x.DoktorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        SeedData(builder);
    }

    private static void SeedData(ModelBuilder builder)
    {
        // Uzmanlıklar
        builder.Entity<Uzmanlik>().HasData(
            new Uzmanlik { Id = 1, Ad = "Kardiyoloji", Aciklama = "Kalp ve damar hastalıkları uzmanı", Ikon = "❤️" },
            new Uzmanlik { Id = 2, Ad = "Nöroloji", Aciklama = "Sinir sistemi hastalıkları uzmanı", Ikon = "🧠" },
            new Uzmanlik { Id = 3, Ad = "Ortopedi", Aciklama = "Kas-iskelet sistemi hastalıkları", Ikon = "🦴" },
            new Uzmanlik { Id = 4, Ad = "Dermatoloji", Aciklama = "Cilt hastalıkları uzmanı", Ikon = "🩺" },
            new Uzmanlik { Id = 5, Ad = "Dahiliye", Aciklama = "İç hastalıkları uzmanı", Ikon = "💊" },
            new Uzmanlik { Id = 6, Ad = "Gastroenteroloji", Aciklama = "Sindirim sistemi hastalıkları", Ikon = "🫁" },
            new Uzmanlik { Id = 7, Ad = "Göz Hastalıkları", Aciklama = "Göz hastalıkları ve cerrahisi", Ikon = "👁️" },
            new Uzmanlik { Id = 8, Ad = "KBB", Aciklama = "Kulak Burun Boğaz Hastalıkları", Ikon = "👂" },
            new Uzmanlik { Id = 9, Ad = "Psikiyatri", Aciklama = "Ruh sağlığı ve hastalıkları", Ikon = "🧘" },
            new Uzmanlik { Id = 10, Ad = "Üroloji", Aciklama = "Üriner sistem hastalıkları", Ikon = "🩻" },
            new Uzmanlik { Id = 11, Ad = "Endokrinoloji", Aciklama = "Hormon ve metabolizma hastalıkları", Ikon = "⚗️" },
            new Uzmanlik { Id = 12, Ad = "Genel Cerrahi", Aciklama = "Cerrahi müdahale gerektiren durumlar", Ikon = "🔪" }
        );

        // Doktorlar
        builder.Entity<Doktor>().HasData(
            new Doktor { Id = 1, Ad = "Ahmet", Soyad = "Yılmaz", Unvan = "Prof. Dr.", UzmanlikId = 1, Biyografi = "20 yıllık kardiyoloji deneyimi", Email = "ahmet.yilmaz@poliklinik.com", Telefon = "0212-555-0001" },
            new Doktor { Id = 2, Ad = "Fatma", Soyad = "Kaya", Unvan = "Doç. Dr.", UzmanlikId = 1, Biyografi = "Koroner arter hastalıkları uzmanı", Email = "fatma.kaya@poliklinik.com", Telefon = "0212-555-0002" },
            new Doktor { Id = 3, Ad = "Mehmet", Soyad = "Demir", Unvan = "Prof. Dr.", UzmanlikId = 2, Biyografi = "Epilepsi ve nöroşirürji uzmanı", Email = "mehmet.demir@poliklinik.com", Telefon = "0212-555-0003" },
            new Doktor { Id = 4, Ad = "Ayşe", Soyad = "Çelik", Unvan = "Dr.", UzmanlikId = 3, Biyografi = "Diz ve kalça protezi cerrahı", Email = "ayse.celik@poliklinik.com", Telefon = "0212-555-0004" },
            new Doktor { Id = 5, Ad = "Ali", Soyad = "Şahin", Unvan = "Doç. Dr.", UzmanlikId = 4, Biyografi = "Dermatoloji ve kozmetik cilt", Email = "ali.sahin@poliklinik.com", Telefon = "0212-555-0005" },
            new Doktor { Id = 6, Ad = "Zeynep", Soyad = "Arslan", Unvan = "Prof. Dr.", UzmanlikId = 5, Biyografi = "Diyabet ve iç hastalıkları uzmanı", Email = "zeynep.arslan@poliklinik.com", Telefon = "0212-555-0006" },
            new Doktor { Id = 7, Ad = "Mustafa", Soyad = "Koç", Unvan = "Dr.", UzmanlikId = 6, Biyografi = "Gastroenteroloji ve endoskopi uzmanı", Email = "mustafa.koc@poliklinik.com", Telefon = "0212-555-0007" },
            new Doktor { Id = 8, Ad = "Elif", Soyad = "Yıldız", Unvan = "Doç. Dr.", UzmanlikId = 7, Biyografi = "Retina ve göz cerrahisi", Email = "elif.yildiz@poliklinik.com", Telefon = "0212-555-0008" },
            new Doktor { Id = 9, Ad = "Can", Soyad = "Öztürk", Unvan = "Dr.", UzmanlikId = 8, Biyografi = "Baş boyun ve kulak cerrahisi", Email = "can.ozturk@poliklinik.com", Telefon = "0212-555-0009" },
            new Doktor { Id = 10, Ad = "Selin", Soyad = "Aktaş", Unvan = "Prof. Dr.", UzmanlikId = 9, Biyografi = "Depresyon ve anksiyete bozuklukları", Email = "selin.aktas@poliklinik.com", Telefon = "0212-555-0010" }
        );

        // Müsaitlik Slotları (Pazartesi-Cuma, 09:00-17:00)
        var slotId = 1;
        var doktorIds = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var gunler = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

        foreach (var doktorId in doktorIds)
        {
            foreach (var gun in gunler)
            {
                builder.Entity<MüsaitlikSlot>().HasData(new MüsaitlikSlot
                {
                    Id = slotId++,
                    DoktorId = doktorId,
                    HaftaGunu = gun,
                    BaslangicSaati = new TimeSpan(9, 0, 0),
                    BitisSaati = new TimeSpan(17, 0, 0),
                    SlotSuresiDakika = 15
                });
            }
        }
    }
}
