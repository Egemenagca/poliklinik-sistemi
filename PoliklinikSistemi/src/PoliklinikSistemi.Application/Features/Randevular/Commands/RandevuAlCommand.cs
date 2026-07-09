using MediatR;
using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Domain.Enums;

namespace PoliklinikSistemi.Application.Features.Randevular.Commands;

public record RandevuAlCommand(
    string HastaId,
    int DoktorId,
    int UzmanlikId,
    DateTime RandevuTarihi,
    TimeSpan RandevuSaati,
    string? Notlar
) : IRequest<RandevuAlResult>;

public record RandevuAlResult(int RandevuId, bool Basarili, string Mesaj);

public class RandevuAlCommandHandler : IRequestHandler<RandevuAlCommand, RandevuAlResult>
{
    private readonly IRandevuRepository _randevuRepo;
    private readonly IMailService _mailService;
    private readonly IHastaRepository _hastaRepo;
    private readonly IDoktorRepository _doktorRepo;

    public RandevuAlCommandHandler(
        IRandevuRepository randevuRepo,
        IMailService mailService,
        IHastaRepository hastaRepo,
        IDoktorRepository doktorRepo)
    {
        _randevuRepo = randevuRepo;
        _mailService = mailService;
        _hastaRepo = hastaRepo;
        _doktorRepo = doktorRepo;
    }

    public async Task<RandevuAlResult> Handle(RandevuAlCommand request, CancellationToken ct)
    {
        // Slot kontrolü
        var slotMusait = await _randevuRepo.SlotMusaitMiAsync(
            request.DoktorId, request.RandevuTarihi, request.RandevuSaati, ct);

        if (!slotMusait)
            return new RandevuAlResult(0, false, "Seçilen saat dilimi dolu veya müsait değil.");

        // Randevu oluştur (otomatik onay)
        var randevu = new Randevu
        {
            HastaId = request.HastaId,
            DoktorId = request.DoktorId,
            UzmanlikId = request.UzmanlikId,
            RandevuTarihi = request.RandevuTarihi,
            RandevuSaati = request.RandevuSaati,
            HastaNotlari = request.Notlar,
            Durum = RandevuDurum.Onaylandi
        };

        Randevu yeniRandevu;
        try
        {
            yeniRandevu = await _randevuRepo.AddAsync(randevu, ct);
            await _randevuRepo.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Aynı anda iki istek gelirse DB'deki unique index devreye girer
            return new RandevuAlResult(0, false, "Seçilen saat dilimi az önce başka bir hasta tarafından alındı. Lütfen farklı bir saat seçiniz.");
        }

        // E-posta onay gönder
        var hasta = await _hastaRepo.GetByIdAsync(request.HastaId, ct);
        var doktor = await _doktorRepo.GetByIdAsync(request.DoktorId, ct);

        if (hasta != null && doktor != null)
        {
            await _mailService.GonderRandevuOnay(
                hasta.Email,
                hasta.TamAd,
                doktor.TamAd,
                request.RandevuTarihi,
                request.RandevuSaati,
                doktor.Uzmanlik?.Ad ?? "");
        }

        return new RandevuAlResult(yeniRandevu.Id, true, "Randevunuz başarıyla alındı ve onaylandı.");
    }
}
