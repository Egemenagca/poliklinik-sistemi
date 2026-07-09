namespace PoliklinikSistemi.Application.Common.Interfaces;

public interface ISlotUreticiService
{
    /// <summary>
    /// Belirtilen doktor ve tarih için müsait zaman slotlarını döndürür.
    /// </summary>
    Task<List<TimeSpan>> GetMüsaitSlotlarAsync(int doktorId, DateTime tarih, CancellationToken ct = default);

    /// <summary>
    /// Doktora ait belirli bir tarih aralığındaki müsait slot listesini döndürür.
    /// </summary>
    Task<Dictionary<DateTime, List<TimeSpan>>> GetAylikMüsaitlikAsync(int doktorId, int yil, int ay, CancellationToken ct = default);
}
