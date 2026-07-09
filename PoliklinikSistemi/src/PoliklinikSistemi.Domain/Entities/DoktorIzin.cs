namespace PoliklinikSistemi.Domain.Entities;

public class DoktorIzin
{
    public int Id { get; set; }
    public int DoktorId { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public string? Aciklama { get; set; }

    // Navigation
    public Doktor Doktor { get; set; } = null!;
}
