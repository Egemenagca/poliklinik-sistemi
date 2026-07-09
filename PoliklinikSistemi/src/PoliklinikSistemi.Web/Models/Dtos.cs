namespace PoliklinikSistemi.Web.Models;

// ─── AUTH ─────────────────────────────────────────────────────────────────────

public class GirisDto
{
    public string Email { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
}

public class KayitDto
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public string? Telefon { get; set; }
}

public class AuthResult
{
    public string Token { get; set; } = string.Empty;
    public KullaniciInfo Kullanici { get; set; } = new();
}

public class RegisterResult
{
    public bool Basarili { get; set; }
    public string[] Hatalar { get; set; } = Array.Empty<string>();
}

public class RegisterErrorResponse
{
    public string? Mesaj { get; set; }
    public string[]? Hatalar { get; set; }
}

public class KullaniciInfo
{
    public string Id { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string Rol { get; set; } = "Hasta";
}

public class ProfilGuncelleDto
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
}

public class SifreDegistirDto
{
    public string MevcutSifre { get; set; } = string.Empty;
    public string YeniSifre { get; set; } = string.Empty;
    public string YeniSifreTekrar { get; set; } = string.Empty;
}

// ─── UZMANLIK & DOKTOR ────────────────────────────────────────────────────────

public class UzmanlikDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Ikon { get; set; } = string.Empty;
}

public class DoktorDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string TamAd { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public string? Fotograf { get; set; }
    public string? Biyografi { get; set; }
    public string? Email { get; set; }
    public string? Telefon { get; set; }
    public UzmanlikDto Uzmanlik { get; set; } = new();
    public int ToplamRandevu { get; set; }
}

public class DoktorDetayDto : DoktorDto
{
    public List<MüsaitlikSlotDto> MusaitlikSlotlari { get; set; } = new();
}

public class MüsaitlikSlotDto
{
    public DayOfWeek HaftaGunu { get; set; }
    public string Baslangic { get; set; } = string.Empty;
    public string Bitis { get; set; } = string.Empty;
    public int SlotSuresiDakika { get; set; }
}

// ─── RANDEVU ──────────────────────────────────────────────────────────────────

public class RandevuAlRequest
{
    public int DoktorId { get; set; }
    public int UzmanlikId { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public string? Notlar { get; set; }

    public RandevuAlRequest() { }
    public RandevuAlRequest(int doktorId, int uzmanlikId, DateTime randevuTarihi, TimeSpan randevuSaati, string? notlar)
    {
        DoktorId = doktorId;
        UzmanlikId = uzmanlikId;
        RandevuTarihi = randevuTarihi;
        RandevuSaati = randevuSaati;
        Notlar = notlar;
    }
}

public class RandevuDto
{
    public int Id { get; set; }
    public string DoktorAdi { get; set; } = string.Empty;
    public string UzmanlikAdi { get; set; } = string.Empty;
    public string? HastaAdi { get; set; }
    public string? HastaEmail { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? HastaNotlari { get; set; }
    public string? DoktorNotlari { get; set; }
    public string? Uzmanlik { get; set; }
}

// ─── CHATBOT ──────────────────────────────────────────────────────────────────

public class ChatbotSonuc
{
    public string? TahminEdilenUzmanlik { get; set; }
    public float GuvenSkoru { get; set; }
    public string BotYaniti { get; set; } = string.Empty;
    public bool RandevuOneriliyor { get; set; }
}

// ─── ADMIN ────────────────────────────────────────────────────────────────────

public class AdminIstatistikDto
{
    public int ToplamHasta { get; set; }
    public int ToplamDoktor { get; set; }
    public int BugunRandevu { get; set; }
    public int BuAyRandevu { get; set; }
    public int IptalEdilenler { get; set; }
    public int ChatbotMesaj { get; set; }
    public int Bekleyenler { get; set; }
    public List<TrendItem> Trend { get; set; } = new();
    public List<UzmanlikDagilimItem> UzmanlikDagilim { get; set; } = new();
}

public class TrendItem
{
    public string Tarih { get; set; } = string.Empty;
    public int Sayi { get; set; }
}

public class UzmanlikDagilimItem
{
    public string Uzmanlik { get; set; } = string.Empty;
    public int Sayi { get; set; }
}

public class AdminKullaniciDto
{
    public string Id { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string TamAd { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool LockoutEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool IsLocked => LockoutEnd.HasValue && LockoutEnd > DateTimeOffset.UtcNow;
}

public class AdminRandevuDto
{
    public int Id { get; set; }
    public string HastaAd { get; set; } = string.Empty;
    public string HastaEmail { get; set; } = string.Empty;
    public string DoktorAd { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? HastaNotlari { get; set; }
    public string? DoktorNotlari { get; set; }
}
