using MediatR;
using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Common.Interfaces;

namespace PoliklinikSistemi.Application.Features.Randevular.Queries;

public record DoktorRandevulariGetirQuery(string Email) : IRequest<List<RandevuDto>>;

public class DoktorRandevulariGetirQueryHandler : IRequestHandler<DoktorRandevulariGetirQuery, List<RandevuDto>>
{
    private readonly IRandevuRepository _randevuRepo;

    public DoktorRandevulariGetirQueryHandler(IRandevuRepository randevuRepo)
    {
        _randevuRepo = randevuRepo;
    }

    public async Task<List<RandevuDto>> Handle(DoktorRandevulariGetirQuery request, CancellationToken cancellationToken)
    {
        var randevular = await _randevuRepo.GetDoktorTumRandevulariAsync(request.Email, cancellationToken);
        return randevular.Select(r => new RandevuDto
        {
            Id = r.Id,
            DoktorAdi = r.Doktor?.TamAd ?? "",      // Gerçek doktor adı
            HastaAdi = r.Hasta != null ? r.Hasta.Ad + " " + r.Hasta.Soyad : "",  // Hasta adı
            UzmanlikAdi = r.Uzmanlik?.Ad ?? "",
            RandevuTarihi = r.RandevuTarihi,
            RandevuSaati = r.RandevuSaati,
            Durum = r.Durum.ToString(),
            HastaNotlari = r.HastaNotlari,
            DoktorNotlari = r.DoktorNotlari,
            DoktorFotograf = ""
        }).ToList();
    }
}
