namespace PoliklinikSistemi.Domain.Entities;

public class ChatbotKonusma
{
    public int Id { get; set; }
    public string HastaId { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; } = DateTime.UtcNow;
    public DateTime SonMesajTarihi { get; set; } = DateTime.UtcNow;
    public bool AktifMi { get; set; } = true;

    // Navigation
    public Hasta Hasta { get; set; } = null!;
    public ICollection<ChatbotMesaj> Mesajlar { get; set; } = new List<ChatbotMesaj>();
}
