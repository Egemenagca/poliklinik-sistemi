using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure.Persistence;

namespace PoliklinikSistemi.Infrastructure.Repositories;

public class DoktorRepository : IDoktorRepository
{
    private readonly AppDbContext _context;
    public DoktorRepository(AppDbContext context) => _context = context;

    public async Task<Doktor?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Doktorlar
            .Include(d => d.Uzmanlik)
            .Include(d => d.MüsaitlikSlotlari)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<List<Doktor>> GetAllAsync(CancellationToken ct = default)
        => await _context.Doktorlar
            .Include(d => d.Uzmanlik)
            .Where(d => d.AktifMi)
            .OrderBy(d => d.Soyad)
            .ToListAsync(ct);

    public async Task<List<Doktor>> GetByUzmanlikAsync(int uzmanlikId, CancellationToken ct = default)
        => await _context.Doktorlar
            .Include(d => d.Uzmanlik)
            .Where(d => d.UzmanlikId == uzmanlikId && d.AktifMi)
            .ToListAsync(ct);

    public async Task<Doktor> AddAsync(Doktor doktor, CancellationToken ct = default)
    {
        await _context.Doktorlar.AddAsync(doktor, ct);
        return doktor;
    }

    public Task UpdateAsync(Doktor doktor, CancellationToken ct = default)
    {
        _context.Doktorlar.Update(doktor);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var doktor = await _context.Doktorlar.FindAsync(id);
        if (doktor != null)
        {
            doktor.AktifMi = false;
            _context.Doktorlar.Update(doktor);
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}

public class UzmanlikRepository : IUzmanlikRepository
{
    private readonly AppDbContext _context;
    public UzmanlikRepository(AppDbContext context) => _context = context;

    public async Task<Uzmanlik?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Uzmanliklar.FindAsync(new object[] { id }, ct);

    public async Task<List<Uzmanlik>> GetAllAsync(CancellationToken ct = default)
        => await _context.Uzmanliklar
            .Where(u => u.AktifMi)
            .OrderBy(u => u.Ad)
            .ToListAsync(ct);

    public async Task<Uzmanlik?> GetByAdAsync(string ad, CancellationToken ct = default)
        => await _context.Uzmanliklar.FirstOrDefaultAsync(u => u.Ad == ad, ct);

    public async Task<Uzmanlik> AddAsync(Uzmanlik uzmanlik, CancellationToken ct = default)
    {
        await _context.Uzmanliklar.AddAsync(uzmanlik, ct);
        return uzmanlik;
    }

    public Task UpdateAsync(Uzmanlik uzmanlik, CancellationToken ct = default)
    {
        _context.Uzmanliklar.Update(uzmanlik);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}

public class HastaRepository : IHastaRepository
{
    private readonly AppDbContext _context;
    public HastaRepository(AppDbContext context) => _context = context;

    public async Task<Hasta?> GetByIdAsync(string id, CancellationToken ct = default)
        => await _context.Hastalar.FindAsync(new object[] { id }, ct);

    public async Task<Hasta?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _context.Hastalar.FirstOrDefaultAsync(h => h.Email == email, ct);

    public async Task<Hasta> AddAsync(Hasta hasta, CancellationToken ct = default)
    {
        await _context.Hastalar.AddAsync(hasta, ct);
        return hasta;
    }

    public Task UpdateAsync(Hasta hasta, CancellationToken ct = default)
    {
        _context.Hastalar.Update(hasta);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
