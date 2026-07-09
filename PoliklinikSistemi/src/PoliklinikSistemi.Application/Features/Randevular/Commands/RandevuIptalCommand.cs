using MediatR;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Enums;

namespace PoliklinikSistemi.Application.Features.Randevular.Commands;

public record RandevuIptalCommand(int RandevuId, string HastaId, string? Neden) : IRequest<bool>;

public class RandevuIptalCommandHandler : IRequestHandler<RandevuIptalCommand, bool>
{
    private readonly IRandevuRepository _randevuRepo;
    private readonly IMailService _mailService;
    private readonly IHastaRepository _hastaRepo;
    private readonly IDoktorRepository _doktorRepo;

    public RandevuIptalCommandHandler(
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

    public async Task<bool> Handle(RandevuIptalCommand request, CancellationToken ct)
    {
        var randevu = await _randevuRepo.GetByIdAsync(request.RandevuId, ct);
        if (randevu == null || randevu.HastaId != request.HastaId)
            return false;

        if (randevu.Durum == RandevuDurum.Tamamlandi)
            return false;

        randevu.Durum = RandevuDurum.Iptal;
        randevu.GuncellenmeTarihi = DateTime.UtcNow;
        await _randevuRepo.UpdateAsync(randevu, ct);
        await _randevuRepo.SaveChangesAsync(ct);

        var hasta = await _hastaRepo.GetByIdAsync(request.HastaId, ct);
        var doktor = await _doktorRepo.GetByIdAsync(randevu.DoktorId, ct);

        if (hasta != null && doktor != null)
        {
            await _mailService.GonderRandevuIptal(
                hasta.Email,
                hasta.TamAd,
                doktor.TamAd,
                randevu.RandevuTarihi,
                request.Neden ?? "Belirtilmedi");
        }

        return true;
    }
}
