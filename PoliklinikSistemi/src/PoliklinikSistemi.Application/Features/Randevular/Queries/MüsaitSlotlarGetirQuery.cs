using MediatR;
using PoliklinikSistemi.Application.Common.Interfaces;

namespace PoliklinikSistemi.Application.Features.Randevular.Queries;

public record MüsaitSlotlarGetirQuery(int DoktorId, DateTime Tarih) : IRequest<List<TimeSpan>>;

public class MüsaitSlotlarGetirQueryHandler : IRequestHandler<MüsaitSlotlarGetirQuery, List<TimeSpan>>
{
    private readonly ISlotUreticiService _slotUretici;

    public MüsaitSlotlarGetirQueryHandler(ISlotUreticiService slotUretici)
    {
        _slotUretici = slotUretici;
    }

    public async Task<List<TimeSpan>> Handle(MüsaitSlotlarGetirQuery request, CancellationToken ct)
    {
        return await _slotUretici.GetMüsaitSlotlarAsync(request.DoktorId, request.Tarih, ct);
    }
}
