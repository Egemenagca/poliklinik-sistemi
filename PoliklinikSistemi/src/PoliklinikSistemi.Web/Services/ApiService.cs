using System.Net.Http.Json;
using System.Text.Json;
using PoliklinikSistemi.Web.Models;

namespace PoliklinikSistemi.Web.Services;

public class ApiService
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    // ─── AUTH ──────────────────────────────────────────────────────────────

    public async Task<AuthResult?> Login(GirisDto dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/giris", dto);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<AuthResult>(_jsonOpts);
        }
        catch { }
        return null;
    }

    public async Task<RegisterResult> Register(KayitDto dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/kayit", dto);
            if (response.IsSuccessStatusCode)
                return new RegisterResult { Basarili = true };

            var errorResponse = await response.Content.ReadFromJsonAsync<RegisterErrorResponse>(_jsonOpts);
            if (errorResponse != null)
            {
                if (errorResponse.Hatalar?.Any() == true)
                    return new RegisterResult { Basarili = false, Hatalar = errorResponse.Hatalar };
                if (!string.IsNullOrEmpty(errorResponse.Mesaj))
                    return new RegisterResult { Basarili = false, Hatalar = new[] { errorResponse.Mesaj } };
            }
        }
        catch { }
        return new RegisterResult { Basarili = false, Hatalar = new[] { "Kayıt işlemi sırasında bir hata oluştu." } };
    }

    public async Task<KullaniciInfo?> GetProfil()
    {
        try { return await _http.GetFromJsonAsync<KullaniciInfo>("api/auth/profil", _jsonOpts); }
        catch { return null; }
    }

    public async Task<(bool Basarili, string Mesaj)> ProfilGuncelle(ProfilGuncelleDto dto)
    {
        try
        {
            var response = await _http.PutAsJsonAsync("api/auth/profil-guncelle", dto);
            if (response.IsSuccessStatusCode) return (true, "Profil güncellendi.");
            var err = await response.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Güncelleme başarısız.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    public async Task<(bool Basarili, string Mesaj)> SifreDegistir(SifreDegistirDto dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/sifre-degistir", dto);
            if (response.IsSuccessStatusCode) return (true, "Şifreniz değiştirildi.");
            var err = await response.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Şifre değiştirme başarısız.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    // ─── UZMANLIK & DOKTOR ─────────────────────────────────────────────────

    public async Task<List<UzmanlikDto>> GetUzmanliklar()
    {
        try { return await _http.GetFromJsonAsync<List<UzmanlikDto>>("api/uzmanliklar", _jsonOpts) ?? new(); }
        catch { return new(); }
    }

    public async Task<List<DoktorDto>> GetDoktorlar(int? uzmanlikId = null)
    {
        try
        {
            var url = uzmanlikId.HasValue ? $"api/doktorlar?uzmanlikId={uzmanlikId}" : "api/doktorlar";
            return await _http.GetFromJsonAsync<List<DoktorDto>>(url, _jsonOpts) ?? new();
        }
        catch { return new(); }
    }

    public async Task<DoktorDetayDto?> GetDoktorDetay(int id)
    {
        try { return await _http.GetFromJsonAsync<DoktorDetayDto>($"api/doktorlar/{id}", _jsonOpts); }
        catch { return null; }
    }

    // ─── RANDEVU ───────────────────────────────────────────────────────────

    public async Task<List<string>> GetMusaitSlotlar(int doktorId, DateTime tarih)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<string>>(
                $"api/randevular/musait-slotlar?doktorId={doktorId}&tarih={tarih:yyyy-MM-dd}", _jsonOpts) ?? new();
        }
        catch { return new(); }
    }

    public async Task<(bool Basarili, string Mesaj)> RandevuAl(RandevuAlRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/randevular/al", request);
            if (response.IsSuccessStatusCode) return (true, "Randevunuz alındı!");
            var err = await response.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Randevu alınamadı.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    public async Task<List<RandevuDto>> GetBenimRandevularim()
    {
        try { return await _http.GetFromJsonAsync<List<RandevuDto>>("api/randevular/benimkiler", _jsonOpts) ?? new(); }
        catch { return new(); }
    }

    public async Task<List<RandevuDto>> GetDoktorRandevulari()
    {
        try { return await _http.GetFromJsonAsync<List<RandevuDto>>("api/randevular/doktorkiler", _jsonOpts) ?? new(); }
        catch { return new(); }
    }

    public async Task<(bool Basarili, string Mesaj)> RandevuIptal(int id, string? neden = null)
    {
        try
        {
            // DELETE isteği body taşıyamaz; HttpRequestMessage kullanıyoruz
            var request = new HttpRequestMessage(HttpMethod.Delete, $"api/randevular/{id}/iptal")
            {
                Content = System.Net.Http.Json.JsonContent.Create(new { neden })
            };
            var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode) return (true, "Randevu iptal edildi.");
            return (false, "İptal işlemi başarısız.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    public async Task<bool> RandevuOnayla(int id)
    {
        try { var r = await _http.PutAsJsonAsync($"api/randevular/{id}/onayla", new {}); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    public async Task<bool> RandevuReddet(int id, string? not = null)
    {
        try { var r = await _http.PutAsJsonAsync($"api/randevular/{id}/reddet", new { not }); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    public async Task<bool> RandevuTamamla(int id, string? not = null)
    {
        try { var r = await _http.PutAsJsonAsync($"api/randevular/{id}/tamamla", new { not }); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    // ─── CHATBOT ───────────────────────────────────────────────────────────

    public async Task<ChatbotSonuc?> ChatbotAnaliz(string sikayet)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/chatbot/analiz", new { sikayet });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ChatbotSonuc>(_jsonOpts);
        }
        catch { }
        return null;
    }

    public async Task<int?> ChatbotKonusmaBaslat()
    {
        try
        {
            var response = await _http.PostAsync("api/chatbot/konusma/baslat", null);
            if (response.IsSuccessStatusCode)
            {
                var res = await response.Content.ReadFromJsonAsync<KonusmaBaslatResponse>(_jsonOpts);
                return res?.KonusmaId;
            }
        }
        catch { }
        return null;
    }

    public async Task<ChatbotSonuc?> ChatbotMesajGonder(int konusmaId, string mesaj)
    {
        try
        {
            var response = await _http.PostAsJsonAsync($"api/chatbot/konusma/{konusmaId}/mesaj", new { mesaj });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ChatbotSonuc>(_jsonOpts);
        }
        catch { }
        return null;
    }

    private class KonusmaBaslatResponse
    {
        public int KonusmaId { get; set; }
    }

    // ─── ADMIN ─────────────────────────────────────────────────────────────

    public async Task<AdminIstatistikDto?> GetAdminIstatistikler()
    {
        try { return await _http.GetFromJsonAsync<AdminIstatistikDto>("api/admin/istatistikler", _jsonOpts); }
        catch { return null; }
    }

    public async Task<List<AdminKullaniciDto>> GetAdminKullanicilar(string? rol = null, string? arama = null)
    {
        try
        {
            var url = "api/admin/kullanicilar";
            var ps = new List<string>();
            if (!string.IsNullOrEmpty(rol)) ps.Add($"rol={rol}");
            if (!string.IsNullOrEmpty(arama)) ps.Add($"arama={Uri.EscapeDataString(arama)}");
            if (ps.Any()) url += "?" + string.Join("&", ps);
            return await _http.GetFromJsonAsync<List<AdminKullaniciDto>>(url, _jsonOpts) ?? new();
        }
        catch { return new(); }
    }

    public async Task<(bool Ok, string Mesaj)> AdminRolDegistir(string id, string yeniRol)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/admin/kullanicilar/{id}/rol", new { yeniRol });
            if (r.IsSuccessStatusCode) return (true, "Rol güncellendi.");
            var err = await r.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Hata.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    public async Task<(bool Ok, string Mesaj)> AdminKilitDegistir(string id, bool kilitle)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/admin/kullanicilar/{id}/kilit", new { kilitle });
            if (r.IsSuccessStatusCode) return (true, kilitle ? "Hesap kilitlendi." : "Kilit açıldı.");
            return (false, "İşlem başarısız.");
        }
        catch { return (false, "Bağlantı hatası."); }
    }

    public async Task<bool> AdminKullaniciSil(string id)
    {
        try { var r = await _http.DeleteAsync($"api/admin/kullanicilar/{id}"); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    public async Task<List<AdminRandevuDto>> GetAdminRandevular(string? durum = null, int? doktorId = null)
    {
        try
        {
            var url = "api/admin/randevular";
            var ps = new List<string>();
            if (!string.IsNullOrEmpty(durum)) ps.Add($"durum={durum}");
            if (doktorId.HasValue) ps.Add($"doktorId={doktorId}");
            if (ps.Any()) url += "?" + string.Join("&", ps);
            return await _http.GetFromJsonAsync<List<AdminRandevuDto>>(url, _jsonOpts) ?? new();
        }
        catch { return new(); }
    }

    public async Task<bool> AdminRandevuDurumGuncelle(int id, string durum)
    {
        try { var r = await _http.PutAsJsonAsync($"api/admin/randevular/{id}/durum", new { durum }); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    public async Task<List<DoktorDto>> GetAdminDoktorlar()
    {
        try { return await _http.GetFromJsonAsync<List<DoktorDto>>("api/admin/doktorlar", _jsonOpts) ?? new(); }
        catch { return new(); }
    }

    public async Task<(bool Ok, string Mesaj)> DoktorEkle(object dto)
    {
        try
        {
            var r = await _http.PostAsJsonAsync("api/doktorlar", dto);
            if (r.IsSuccessStatusCode) return (true, "Doktor başarıyla eklendi.");
            var err = await r.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Doktor eklenirken bir hata oluştu.");
        }
        catch { return (false, "Bağlantı hatası. Sunucuya erişilemiyor."); }
    }

    public async Task<(bool Ok, string Mesaj)> DoktorGuncelle(int id, object dto)
    {
        try
        {
            var r = await _http.PutAsJsonAsync($"api/doktorlar/{id}", dto);
            if (r.IsSuccessStatusCode) return (true, "Doktor bilgileri güncellendi.");
            var err = await r.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Güncelleme sırasında bir hata oluştu.");
        }
        catch { return (false, "Bağlantı hatası. Sunucuya erişilemiyor."); }
    }

    public async Task<(bool Ok, string Mesaj)> UzmanlikEkle(string ad, string ikon, string aciklama)
    {
        try
        {
            var r = await _http.PostAsJsonAsync("api/uzmanliklar", new { ad, ikon, aciklama });
            if (r.IsSuccessStatusCode) return (true, "Uzmanlık alanı başarıyla eklendi.");
            var err = await r.Content.ReadFromJsonAsync<ErrorDto>(_jsonOpts);
            return (false, err?.Mesaj ?? "Uzmanlık eklenirken bir hata oluştu.");
        }
        catch { return (false, "Bağlantı hatası. Sunucuya erişilemiyor."); }
    }

    public async Task<bool> DoktorSil(int id)
    {
        try { var r = await _http.DeleteAsync($"api/doktorlar/{id}"); return r.IsSuccessStatusCode; }
        catch { return false; }
    }

    // ─── YARDIMCI ─────────────────────────────────────────────────────────

    private class ErrorDto { public string? Mesaj { get; set; } }
}
