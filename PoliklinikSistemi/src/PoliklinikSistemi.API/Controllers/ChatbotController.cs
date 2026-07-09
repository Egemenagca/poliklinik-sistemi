using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace PoliklinikSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly IChatbotService _chatbotService;
    private readonly AppDbContext _context;

    public ChatbotController(IChatbotService chatbotService, AppDbContext context)
    {
        _chatbotService = chatbotService;
        _context = context;
    }

    [HttpPost("analiz")]
    [AllowAnonymous]
    public IActionResult Analiz([FromBody] SikayetAnalizDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Sikayet))
            return BadRequest(new { mesaj = "Şikayetinizi yazınız." });

        var sonuc = _chatbotService.SikayetAnaliz(dto.Sikayet);
        return Ok(sonuc);
    }

    [HttpPost("konusma/baslat")]
    [Authorize]
    public async Task<IActionResult> KonusmaBaslat()
    {
        var hastaId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (hastaId == null) return Unauthorized();

        var konusma = new Domain.Entities.ChatbotKonusma
        {
            HastaId = hastaId,
            BaslangicTarihi = DateTime.UtcNow,
            SonMesajTarihi = DateTime.UtcNow
        };

        _context.ChatbotKonusmalari.Add(konusma);
        await _context.SaveChangesAsync();

        return Ok(new { konusmaId = konusma.Id });
    }

    [HttpPost("konusma/{konusmaId}/mesaj")]
    [Authorize]
    public async Task<IActionResult> MesajGonder(int konusmaId, [FromBody] MesajDto dto)
    {
        var konusma = await _context.ChatbotKonusmalari
            .FirstOrDefaultAsync(k => k.Id == konusmaId);
        if (konusma == null) return NotFound();

        // Hasta mesajını kaydet
        var hastaMesaji = new Domain.Entities.ChatbotMesaj
        {
            KonusmaId = konusmaId,
            HastaMesajiMi = true,
            Icerik = dto.Mesaj,
            Tarih = DateTime.UtcNow
        };
        _context.ChatbotMesajlari.Add(hastaMesaji);

        // Kullanıcı girdisini normalize et
        string temizMesaj = dto.Mesaj.ToLower().Trim();
        temizMesaj = new string(temizMesaj.Where(c => !char.IsPunctuation(c)).ToArray()).Trim();

        var onayKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "evet", "olur", "öner", "oner", "önerir misin", "onerir misin", "göster", "goster", "lütfen",
            "lutfen", "yes", "istiyorum", "doktor öner", "doktor oner", "hadi öner", "hadi oner",
            "tavsiye et", "ok", "tabii", "tabiki", "tabi", "gösterir misin", "gosterir misin", 
            "doktorları göster", "doktorlari goster", "önerirseniz sevinirim"
        };

        var retKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "hayır", "hayir", "istemiyorum", "kalsın", "kalsin", "yok", "no", "gerek yok", "istemem", "kalsın teşekkürler"
        };

        // Son bot mesajındaki önerilen uzmanlığı al (Dahiliye hariç veya son geçerli tahmini)
        var sonBotMesaji = await _context.ChatbotMesajlari
            .Where(m => m.KonusmaId == konusmaId && !m.HastaMesajiMi && m.TahminEdilenUzmanlik != null)
            .OrderByDescending(m => m.Tarih)
            .FirstOrDefaultAsync();

        UzmanlikTahminiSonuc analiz;

        if (sonBotMesaji != null && onayKelimeleri.Contains(temizMesaj))
        {
            var uzmanlikAdi = sonBotMesaji.TahminEdilenUzmanlik;
            var doktorlar = await _context.Doktorlar
                .Include(d => d.Uzmanlik)
                .Where(d => d.AktifMi && d.Uzmanlik.Ad == uzmanlikAdi)
                .Take(3)
                .ToListAsync();

            string botYanit;
            if (doktorlar.Any())
            {
                var drListesi = string.Join("\n", doktorlar.Select(d => $"👨‍⚕️ **{d.TamAd}** ({d.Uzmanlik.Ad})"));
                botYanit = $"Memnuniyetle! **{uzmanlikAdi}** bölümümüzdeki uygun doktorlarımız:\n\n{drListesi}\n\nBu doktorlarımızdan dilediğinize randevu almak için yukarıdaki **Randevu Al** butonuna tıklayabilir veya menüden Randevu Al sayfasına gidebilirsiniz. 📅";
            }
            else
            {
                botYanit = $"Şu anda **{uzmanlikAdi}** bölümümüzde aktif doktorumuz bulunmamaktadır. Ancak yine de randevu sistemimizden kontrol etmek isteyebilirsiniz.";
            }

            analiz = new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = uzmanlikAdi,
                GuvenSkoru = sonBotMesaji.GuvenSkoru.GetValueOrDefault(),
                BotYaniti = botYanit,
                RandevuOneriliyor = true
            };
        }
        else if (sonBotMesaji != null && retKelimeleri.Contains(temizMesaj))
        {
            analiz = new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = null,
                GuvenSkoru = 1.0f,
                BotYaniti = "Peki, nasıl isterseniz. Başka bir şikayetiniz veya yardımcı olabileceğim bir konu var mı? 🌸",
                RandevuOneriliyor = false
            };
        }
        else
        {
            // ML analizi
            analiz = _chatbotService.SikayetAnaliz(dto.Mesaj);
        }

        // Bot yanıtını kaydet
        var botMesaji = new Domain.Entities.ChatbotMesaj
        {
            KonusmaId = konusmaId,
            HastaMesajiMi = false,
            Icerik = analiz.BotYaniti,
            TahminEdilenUzmanlik = analiz.TahminEdilenUzmanlik,
            GuvenSkoru = analiz.GuvenSkoru,
            Tarih = DateTime.UtcNow
        };
        _context.ChatbotMesajlari.Add(botMesaji);

        konusma.SonMesajTarihi = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            botYaniti = analiz.BotYaniti,
            tahminEdilenUzmanlik = analiz.TahminEdilenUzmanlik,
            guvenSkoru = analiz.GuvenSkoru,
            randevuOneriliyor = analiz.RandevuOneriliyor
        });
    }
}

public record SikayetAnalizDto(string Sikayet);
public record MesajDto(string Mesaj);
