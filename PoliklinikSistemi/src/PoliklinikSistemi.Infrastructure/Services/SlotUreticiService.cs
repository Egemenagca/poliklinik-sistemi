using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure.Persistence;

namespace PoliklinikSistemi.Infrastructure.Services;

public class SlotUreticiService : ISlotUreticiService
{
    private readonly AppDbContext _context;

    public SlotUreticiService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimeSpan>> GetMüsaitSlotlarAsync(int doktorId, DateTime tarih, CancellationToken ct = default)
    {
        // Hafta günü şablonu al
        var haftagunu = tarih.DayOfWeek;
        var slotlar = await _context.MüsaitlikSlotlari
            .Where(s => s.DoktorId == doktorId && s.HaftaGunu == haftagunu && s.AktifMi)
            .ToListAsync(ct);

        if (!slotlar.Any())
            return new List<TimeSpan>();

        // İzin günü kontrolü
        var izinVar = await _context.DoktorIzinleri.AnyAsync(
            i => i.DoktorId == doktorId &&
                 i.BaslangicTarihi.Date <= tarih.Date &&
                 i.BitisTarihi.Date >= tarih.Date, ct);

        if (izinVar)
            return new List<TimeSpan>();

        // Alınan randevuları al
        var alinmisSaatler = await _context.Randevular
            .Where(r => r.DoktorId == doktorId &&
                        r.RandevuTarihi.Date == tarih.Date &&
                        r.Durum != Domain.Enums.RandevuDurum.Iptal)
            .Select(r => r.RandevuSaati)
            .ToListAsync(ct);

        // Slotları üret
        var müsaitSlotlar = new List<TimeSpan>();

        foreach (var slot in slotlar)
        {
            var current = slot.BaslangicSaati;
            while (current + TimeSpan.FromMinutes(slot.SlotSuresiDakika) <= slot.BitisSaati)
            {
                // Geçmiş saatleri gösterme
                var slotTarihi = tarih.Date + current;
                if (slotTarihi > DateTime.UtcNow && !alinmisSaatler.Contains(current))
                {
                    müsaitSlotlar.Add(current);
                }
                current = current.Add(TimeSpan.FromMinutes(slot.SlotSuresiDakika));
            }
        }

        return müsaitSlotlar.OrderBy(s => s).ToList();
    }

    public async Task<Dictionary<DateTime, List<TimeSpan>>> GetAylikMüsaitlikAsync(
        int doktorId, int yil, int ay, CancellationToken ct = default)
    {
        var sonuc = new Dictionary<DateTime, List<TimeSpan>>();
        var baslangic = new DateTime(yil, ay, 1);
        var bitis = baslangic.AddMonths(1);

        for (var tarih = baslangic; tarih < bitis; tarih = tarih.AddDays(1))
        {
            var slotlar = await GetMüsaitSlotlarAsync(doktorId, tarih, ct);
            if (slotlar.Any())
                sonuc[tarih] = slotlar;
        }

        return sonuc;
    }
}
