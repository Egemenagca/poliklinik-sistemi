using PoliklinikSistemi.Domain.Enums;

namespace PoliklinikSistemi.Domain.Entities;

public class MüsaitlikSlot
{
    public int Id { get; set; }
    public int DoktorId { get; set; }
    public DayOfWeek HaftaGunu { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
    public int SlotSuresiDakika { get; set; } = 15;
    public bool AktifMi { get; set; } = true;

    // Navigation
    public Doktor Doktor { get; set; } = null!;
}
