using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Enums;
using PoliklinikSistemi.Infrastructure.Persistence;

namespace PoliklinikSistemi.Infrastructure.Jobs;

public class HatirlatmaJobService
{
    private readonly AppDbContext _context;
    private readonly IMailService _mailService;
    private readonly ILogger<HatirlatmaJobService> _logger;

    public HatirlatmaJobService(
        AppDbContext context,
        IMailService mailService,
        ILogger<HatirlatmaJobService> logger)
    {
        _context = context;
        _mailService = mailService;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task RandevuHatirlatmalariniGonder()
    {
        var simdi = DateTime.UtcNow;
        var sinir24Saat = simdi.AddHours(24);
        var sinir25Saat = simdi.AddHours(25); // 24-25 saat aralığındakileri al

        var yaklasanRandevular = await _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor)
            .Include(r => r.Uzmanlik)
            .Where(r => r.Durum == RandevuDurum.Onaylandi &&
                        !r.HatirlaticiGonderildi &&
                        r.RandevuTarihi >= sinir24Saat &&
                        r.RandevuTarihi <= sinir25Saat)
            .ToListAsync();

        _logger.LogInformation("[HATIRLATMA] {Count} randevu için hatırlatma gönderiliyor.", yaklasanRandevular.Count);

        foreach (var randevu in yaklasanRandevular)
        {
            try
            {
                if (randevu.Hasta == null || randevu.Doktor == null)
                {
                    _logger.LogWarning("[HATIRLATMA] Randevu #{Id} için Hasta veya Doktor bilgisi eksik, atlanıyor.", randevu.Id);
                    continue;
                }

                await _mailService.GonderRandevuHatirlama(
                    randevu.Hasta.Email,
                    randevu.Hasta.TamAd,
                    randevu.Doktor.TamAd,
                    randevu.RandevuTarihi,
                    randevu.RandevuSaati);

                randevu.HatirlaticiGonderildi = true;
                _context.Randevular.Update(randevu);

                _logger.LogInformation("[HATIRLATMA] Gönderildi: {Email}", randevu.Hasta.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[HATIRLATMA] Hata: {Email}", randevu.Hasta?.Email ?? "bilinmiyor");
            }
        }

        await _context.SaveChangesAsync();
    }

    [AutomaticRetry(Attempts = 2)]
    public async Task TamamlananRandevulariGuncelle()
    {
        var simdi = DateTime.UtcNow;
        var bugun = simdi.Date;
        var adaylar = await _context.Randevular
            .Where(r => r.Durum == RandevuDurum.Onaylandi &&
                        r.RandevuTarihi <= bugun)
            .ToListAsync();

        var tamamlananlar = adaylar
            .Where(r => r.RandevuTarihi.Add(r.RandevuSaati) < simdi.AddMinutes(-30))
            .ToList();

        foreach (var randevu in tamamlananlar)
        {
            randevu.Durum = RandevuDurum.Tamamlandi;
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("[TAMAMLAMA] {Count} randevu tamamlandı olarak işaretlendi.", tamamlananlar.Count);
    }
}
