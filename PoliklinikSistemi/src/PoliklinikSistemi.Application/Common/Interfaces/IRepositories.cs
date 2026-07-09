using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Domain.Enums;

namespace PoliklinikSistemi.Application.Common.Interfaces;

public interface IRandevuRepository
{
    Task<Randevu?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Randevu>> GetHastaRandevulariAsync(string hastaId, CancellationToken ct = default);
    Task<List<Randevu>> GetDoktorGunlukRandevulariAsync(int doktorId, DateTime tarih, CancellationToken ct = default);
    Task<List<Randevu>> GetDoktorTumRandevulariAsync(string email, CancellationToken ct = default);
    Task<List<Randevu>> GetYaklasanRandevularAsync(TimeSpan oncelik, CancellationToken ct = default);
    Task<List<DateTime>> GetAlinanSlotlarAsync(int doktorId, DateTime tarih, CancellationToken ct = default);
    Task<bool> SlotMusaitMiAsync(int doktorId, DateTime tarih, TimeSpan saat, CancellationToken ct = default);
    Task<Randevu> AddAsync(Randevu randevu, CancellationToken ct = default);
    Task UpdateAsync(Randevu randevu, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IDoktorRepository
{
    Task<Doktor?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Doktor>> GetAllAsync(CancellationToken ct = default);
    Task<List<Doktor>> GetByUzmanlikAsync(int uzmanlikId, CancellationToken ct = default);
    Task<Doktor> AddAsync(Doktor doktor, CancellationToken ct = default);
    Task UpdateAsync(Doktor doktor, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IUzmanlikRepository
{
    Task<Uzmanlik?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Uzmanlik>> GetAllAsync(CancellationToken ct = default);
    Task<Uzmanlik?> GetByAdAsync(string ad, CancellationToken ct = default);
    Task<Uzmanlik> AddAsync(Uzmanlik uzmanlik, CancellationToken ct = default);
    Task UpdateAsync(Uzmanlik uzmanlik, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IHastaRepository
{
    Task<Hasta?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<Hasta?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Hasta> AddAsync(Hasta hasta, CancellationToken ct = default);
    Task UpdateAsync(Hasta hasta, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
