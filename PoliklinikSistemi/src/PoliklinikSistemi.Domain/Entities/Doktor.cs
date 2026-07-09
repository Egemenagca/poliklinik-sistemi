namespace PoliklinikSistemi.Domain.Entities;

public class Doktor
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public int UzmanlikId { get; set; }
    public string? Fotograf { get; set; }
    public string? Biyografi { get; set; }
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

    // Navigation
    public Uzmanlik Uzmanlik { get; set; } = null!;
    public ICollection<MüsaitlikSlot> MüsaitlikSlotlari { get; set; } = new List<MüsaitlikSlot>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public ICollection<DoktorIzin> Izinler { get; set; } = new List<DoktorIzin>();

    public string TamAd => $"{Unvan} {Ad} {Soyad}".Trim();
}
