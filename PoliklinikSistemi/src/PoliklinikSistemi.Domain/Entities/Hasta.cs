namespace PoliklinikSistemi.Domain.Entities;

public class Hasta
{
    public string Id { get; set; } = string.Empty; // ApplicationUser Id ile eşleşir
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public string? Cinsiyet { get; set; }
    public string? KanGrubu { get; set; }
    public string? Adres { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public ICollection<ChatbotKonusma> Konusmalar { get; set; } = new List<ChatbotKonusma>();

    public string TamAd => $"{Ad} {Soyad}".Trim();
}
