using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure.Persistence;

namespace PoliklinikSistemi.Infrastructure.Repositories;

public class RandevuRepository : IRandevuRepository
{
    private readonly AppDbContext _context;

    public RandevuRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Randevu?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor).ThenInclude(d => d.Uzmanlik)
            .Include(r => r.Uzmanlik)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<List<Randevu>> GetHastaRandevulariAsync(string hastaId, CancellationToken ct = default)
        => await _context.Randevular
            .Include(r => r.Doktor).ThenInclude(d => d.Uzmanlik)
            .Include(r => r.Uzmanlik)
            .Where(r => r.HastaId == hastaId)
            .OrderByDescending(r => r.RandevuTarihi)
            .ToListAsync(ct);

    public async Task<List<Randevu>> GetDoktorGunlukRandevulariAsync(int doktorId, DateTime tarih, CancellationToken ct = default)
        => await _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Uzmanlik)
            .Where(r => r.DoktorId == doktorId &&
                        r.RandevuTarihi.Date == tarih.Date &&
                        r.Durum != Domain.Enums.RandevuDurum.Iptal)
            .OrderBy(r => r.RandevuSaati)
            .ToListAsync(ct);

    public async Task<List<Randevu>> GetDoktorTumRandevulariAsync(string email, CancellationToken ct = default)
        => await _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Uzmanlik)
            .Include(r => r.Doktor)
            .Where(r => r.Doktor.Email == email)
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.RandevuSaati)
            .ToListAsync(ct);

    public async Task<List<Randevu>> GetYaklasanRandevularAsync(TimeSpan oncelik, CancellationToken ct = default)
    {
        var simdi = DateTime.UtcNow;
        var sinir = simdi.Add(oncelik);
        return await _context.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor)
            .Include(r => r.Uzmanlik)
            .Where(r => r.Durum == Domain.Enums.RandevuDurum.Onaylandi &&
                        !r.HatirlaticiGonderildi &&
                        r.RandevuTarihi >= simdi &&
                        r.RandevuTarihi <= sinir)
            .ToListAsync(ct);
    }

    public async Task<List<DateTime>> GetAlinanSlotlarAsync(int doktorId, DateTime tarih, CancellationToken ct = default)
    {
        var randevular = await _context.Randevular
            .Where(r => r.DoktorId == doktorId &&
                        r.RandevuTarihi.Date == tarih.Date &&
                        r.Durum != Domain.Enums.RandevuDurum.Iptal)
            .ToListAsync(ct);

        return randevular
            .Select(r => r.RandevuTarihi.Date + r.RandevuSaati)
            .ToList();
    }

    public async Task<bool> SlotMusaitMiAsync(int doktorId, DateTime tarih, TimeSpan saat, CancellationToken ct = default)
    {
        var varMi = await _context.Randevular.AnyAsync(r =>
            r.DoktorId == doktorId &&
            r.RandevuTarihi.Date == tarih.Date &&
            r.RandevuSaati == saat &&
            r.Durum != Domain.Enums.RandevuDurum.Iptal, ct);
        return !varMi;
    }

    public async Task<Randevu> AddAsync(Randevu randevu, CancellationToken ct = default)
    {
        await _context.Randevular.AddAsync(randevu, ct);
        return randevu;
    }

    public Task UpdateAsync(Randevu randevu, CancellationToken ct = default)
    {
        _context.Randevular.Update(randevu);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
