namespace PoliklinikSistemi.Domain.Entities;

public class Uzmanlik
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Ikon { get; set; } = "mekan";
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

    public ICollection<Doktor> Doktorlar { get; set; } = new List<Doktor>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
