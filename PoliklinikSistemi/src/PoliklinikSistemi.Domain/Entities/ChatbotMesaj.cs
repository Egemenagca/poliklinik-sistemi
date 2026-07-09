namespace PoliklinikSistemi.Domain.Entities;

public class ChatbotMesaj
{
    public int Id { get; set; }
    public int KonusmaId { get; set; }
    public bool HastaMesajiMi { get; set; } // true = hasta, false = bot
    public string Icerik { get; set; } = string.Empty;
    public string? TahminEdilenUzmanlik { get; set; }
    public float? GuvenSkoru { get; set; }
    public DateTime Tarih { get; set; } = DateTime.UtcNow;

    // Navigation
    public ChatbotKonusma Konusma { get; set; } = null!;
}
