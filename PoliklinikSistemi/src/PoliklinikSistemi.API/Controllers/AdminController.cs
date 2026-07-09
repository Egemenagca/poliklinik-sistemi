using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Domain.Enums;
using PoliklinikSistemi.Infrastructure.Identity;
using PoliklinikSistemi.Infrastructure.Persistence;
using System.Security.Claims;

namespace PoliklinikSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;

    public AdminController(UserManager<ApplicationUser> userManager, AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // ─── İSTATİSTİKLER ───────────────────────────────────────────────────

    [HttpGet("istatistikler")]
    public async Task<IActionResult> GetIstatistikler()
    {
        var bugun = DateTime.UtcNow.Date;
        var buAyBaslangic = new DateTime(bugun.Year, bugun.Month, 1);

        var toplamHasta   = await _context.Hastalar.CountAsync();
        var toplamDoktor  = await _context.Doktorlar.CountAsync();
        var bugunRandevu  = await _context.Randevular.CountAsync(r => r.RandevuTarihi.Date == bugun);
        var buAyRandevu   = await _context.Randevular.CountAsync(r => r.RandevuTarihi >= buAyBaslangic);
        var iptalEdilenler= await _context.Randevular.CountAsync(r => r.Durum == RandevuDurum.Iptal && r.RandevuTarihi >= buAyBaslangic);
        var chatbotMesaj  = await _context.ChatbotMesajlari.CountAsync(m => m.Tarih >= DateTime.UtcNow.AddDays(-30));
        var bekleyenler   = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurum.Bekliyor);

        var trendDb = await _context.Randevular
            .Where(r => r.RandevuTarihi >= DateTime.UtcNow.AddDays(-7))
            .GroupBy(r => r.RandevuTarihi.Date)
            .Select(g => new { Tarih = g.Key, Sayi = g.Count() })
            .ToListAsync();

        var trend = trendDb
            .Select(x => new { tarih = x.Tarih.ToString("dd MMM"), sayi = x.Sayi })
            .OrderBy(x => x.tarih)
            .ToList();

        // Uzmanlık bazlı dağılım
        var uzmanlikDagilim = await _context.Randevular
            .Include(r => r.Uzmanlik)
            .GroupBy(r => r.Uzmanlik!.Ad)
            .Select(g => new { uzmanlik = g.Key, sayi = g.Count() })
            .OrderByDescending(x => x.sayi)
            .Take(6)
            .ToListAsync();

        return Ok(new
        {
            toplamHasta,
            toplamDoktor,
            bugunRandevu,
            buAyRandevu,
            iptalEdilenler,
            chatbotMesaj,
            bekleyenler,
            trend,
            uzmanlikDagilim
        });
    }

    // ─── KULLANICI YÖNETİMİ ──────────────────────────────────────────────

    [HttpGet("kullanicilar")]
    public async Task<IActionResult> GetKullanicilar([FromQuery] string? rol, [FromQuery] string? arama)
    {
        var users = _userManager.Users.AsQueryable();

        if (!string.IsNullOrEmpty(arama))
            users = users.Where(u => u.Ad.Contains(arama) || u.Soyad.Contains(arama) || u.Email!.Contains(arama));

        // Rol filtresini SQL sorgusuna dahil et (bellekte değil)
        if (!string.IsNullOrEmpty(rol))
            users = users.Where(u => u.Rol == rol);

        var liste = await users.Select(u => new
        {
            u.Id,
            u.Ad,
            u.Soyad,
            tamAd = u.Ad + " " + u.Soyad,
            u.Email,
            u.Rol,
            u.LockoutEnabled,
            u.LockoutEnd
        }).ToListAsync();

        return Ok(liste.OrderBy(u => u.Ad));
    }

    [HttpPut("kullanicilar/{id}/rol")]
    public async Task<IActionResult> RolDegistir(string id, [FromBody] RolDegistirDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        // Kendini admin'den çıkaramazsın
        var aktifId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == aktifId && dto.YeniRol != "Admin")
            return BadRequest(new { mesaj = "Kendi rolünüzü değiştiremezsiniz." });

        var eskiRoller = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, eskiRoller);
        await _userManager.AddToRoleAsync(user, dto.YeniRol);
        user.Rol = dto.YeniRol;
        await _userManager.UpdateAsync(user);

        return Ok(new { mesaj = $"Kullanıcı rolü {dto.YeniRol} olarak güncellendi." });
    }

    [HttpPut("kullanicilar/{id}/kilit")]
    public async Task<IActionResult> KilitDegistir(string id, [FromBody] KilitDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var aktifId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == aktifId)
            return BadRequest(new { mesaj = "Kendi hesabınızı kilitleyemezsiniz." });

        if (dto.Kilitle)
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        }
        else
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }

        return Ok(new { mesaj = dto.Kilitle ? "Hesap kilitlendi." : "Hesap kilidi açıldı." });
    }

    [HttpDelete("kullanicilar/{id}")]
    public async Task<IActionResult> KullaniciSil(string id)
    {
        var aktifId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == aktifId)
            return BadRequest(new { mesaj = "Kendi hesabınızı silemezsiniz." });

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        // Hasta randevularını iptal et
        var randevular = await _context.Randevular.Where(r => r.HastaId == id).ToListAsync();
        foreach (var r in randevular)
                r.Durum = RandevuDurum.Iptal;

        await _context.SaveChangesAsync();
        await _userManager.DeleteAsync(user);
        return Ok(new { mesaj = "Kullanıcı silindi." });
    }

    // ─── RANDEVU YÖNETİMİ ────────────────────────────────────────────────

    [HttpGet("randevular")]
    public async Task<IActionResult> GetTumRandevular(
        [FromQuery] DateTime? baslangic,
        [FromQuery] DateTime? bitis,
        [FromQuery] string? durum,
        [FromQuery] int? doktorId)
    {
        var query = _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor)
            .Include(r => r.Uzmanlik)
            .AsQueryable();

        if (baslangic.HasValue)  query = query.Where(r => r.RandevuTarihi >= baslangic.Value);
        if (bitis.HasValue)      query = query.Where(r => r.RandevuTarihi <= bitis.Value);
        if (doktorId.HasValue)   query = query.Where(r => r.DoktorId == doktorId);
        if (!string.IsNullOrEmpty(durum) && Enum.TryParse<RandevuDurum>(durum, out var durumEnum))
            query = query.Where(r => r.Durum == durumEnum);

        var randevular = await query
            .OrderByDescending(r => r.RandevuTarihi)
            .Select(r => new
            {
                r.Id,
                hastaAd = r.Hasta!.Ad + " " + r.Hasta.Soyad,
                hastaEmail = r.Hasta.Email,
                doktorAd = r.Doktor!.Unvan + " " + r.Doktor.Ad + " " + r.Doktor.Soyad,
                uzmanlik = r.Uzmanlik!.Ad,
                r.RandevuTarihi,
                r.RandevuSaati,
                durum = r.Durum.ToString(),
                r.HastaNotlari,
                r.DoktorNotlari
            })
            .ToListAsync();

        return Ok(randevular);
    }

    [HttpPut("randevular/{id}/durum")]
    public async Task<IActionResult> RandevuDurumGuncelle(int id, [FromBody] DurumDto dto)
    {
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        if (Enum.TryParse<RandevuDurum>(dto.Durum, out var durum))
        {
            randevu.Durum = durum;
            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Randevu durumu güncellendi." });
        }
        return BadRequest(new { mesaj = "Geçersiz durum değeri." });
    }

    // ─── DOKTOR YÖNETİMİ ─────────────────────────────────────────────────

    [HttpGet("doktorlar")]
    public async Task<IActionResult> GetDoktorlar()
    {
        var doktorlar = await _context.Doktorlar
            .Include(d => d.Uzmanlik)
            .Include(d => d.Randevular)
            .Select(d => new
            {
                d.Id,
                d.Ad,
                d.Soyad,
                d.Unvan,
                tamAd = d.TamAd,
                d.Email,
                d.Telefon,
                d.Biyografi,
                uzmanlik = d.Uzmanlik == null ? null : new { d.Uzmanlik.Id, d.Uzmanlik.Ad, d.Uzmanlik.Ikon },
                toplamRandevu = d.Randevular.Count
            })
            .OrderBy(d => d.Ad)
            .ToListAsync();

        return Ok(doktorlar);
    }

    // ─── CHATBOT İSTATİSTİKLERİ ──────────────────────────────────────────

    [HttpGet("chatbot-istatistik")]
    public async Task<IActionResult> GetChatbotIstatistik()
    {
        var son30Gun = DateTime.UtcNow.AddDays(-30);
        var toplamKonusma = await _context.ChatbotKonusmalari.CountAsync(k => k.BaslangicTarihi >= son30Gun);
        var toplamMesaj   = await _context.ChatbotMesajlari.CountAsync(m => m.Tarih >= son30Gun);

        var populerUzmanliklar = await _context.ChatbotMesajlari
            .Where(m => !m.HastaMesajiMi && m.TahminEdilenUzmanlik != null && m.Tarih >= son30Gun)
            .GroupBy(m => m.TahminEdilenUzmanlik)
            .Select(g => new { uzmanlik = g.Key, sayi = g.Count() })
            .OrderByDescending(x => x.sayi)
            .Take(5)
            .ToListAsync();

        return Ok(new { toplamKonusma, toplamMesaj, populerUzmanliklar });
    }
}

public record RolDegistirDto(string YeniRol);
public record KilitDto(bool Kilitle);
public record DurumDto(string Durum);
