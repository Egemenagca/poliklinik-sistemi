using PoliklinikSistemi.Domain.Enums;

namespace PoliklinikSistemi.Domain.Entities;

public class Randevu
{
    public int Id { get; set; }
    public string HastaId { get; set; } = string.Empty;
    public int DoktorId { get; set; }
    public int UzmanlikId { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public RandevuDurum Durum { get; set; } = RandevuDurum.Onaylandi;
    public string? HastaNotlari { get; set; }
    public string? DoktorNotlari { get; set; }
    public bool HatirlaticiGonderildi { get; set; } = false;
    public bool DegerlendirmeGonderildi { get; set; } = false;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? GuncellenmeTarihi { get; set; }

    // Navigation
    public Hasta Hasta { get; set; } = null!;
    public Doktor Doktor { get; set; } = null!;
    public Uzmanlik Uzmanlik { get; set; } = null!;
}
