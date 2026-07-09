using MediatR;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;

namespace PoliklinikSistemi.Application.Features.Randevular.Queries;

public record HastaRandevulariGetirQuery(string HastaId) : IRequest<List<RandevuDto>>;

public class RandevuDto
{
    public int Id { get; set; }
    public string DoktorAdi { get; set; } = string.Empty;
    public string UzmanlikAdi { get; set; } = string.Empty;
    public string? HastaAdi { get; set; }  // Doktor ekranında gösterilmek üzere eklendi
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan RandevuSaati { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? HastaNotlari { get; set; }
    public string? DoktorNotlari { get; set; }
    public string DoktorFotograf { get; set; } = string.Empty;
}

public class HastaRandevulariGetirQueryHandler : IRequestHandler<HastaRandevulariGetirQuery, List<RandevuDto>>
{
    private readonly IRandevuRepository _randevuRepo;

    public HastaRandevulariGetirQueryHandler(IRandevuRepository randevuRepo)
    {
        _randevuRepo = randevuRepo;
    }

    public async Task<List<RandevuDto>> Handle(HastaRandevulariGetirQuery request, CancellationToken ct)
    {
        var randevular = await _randevuRepo.GetHastaRandevulariAsync(request.HastaId, ct);
        return randevular.Select(r => new RandevuDto
        {
            Id = r.Id,
            DoktorAdi = r.Doktor?.TamAd ?? "",
            UzmanlikAdi = r.Uzmanlik?.Ad ?? "",
            RandevuTarihi = r.RandevuTarihi,
            RandevuSaati = r.RandevuSaati,
            Durum = r.Durum.ToString(),
            HastaNotlari = r.HastaNotlari,
            DoktorNotlari = r.DoktorNotlari,
            DoktorFotograf = r.Doktor?.Fotograf ?? ""
        }).ToList();
    }
}
