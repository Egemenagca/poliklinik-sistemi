using FluentValidation;
using PoliklinikSistemi.Application.Features.Randevular.Commands;

namespace PoliklinikSistemi.Application.Features.Randevular.Validators;

public class RandevuAlCommandValidator : AbstractValidator<RandevuAlCommand>
{
    public RandevuAlCommandValidator()
    {
        RuleFor(x => x.HastaId)
            .NotEmpty().WithMessage("Hasta kimliği zorunludur.");

        RuleFor(x => x.DoktorId)
            .GreaterThan(0).WithMessage("Geçerli bir doktor seçmelisiniz.");

        RuleFor(x => x.UzmanlikId)
            .GreaterThan(0).WithMessage("Geçerli bir uzmanlık seçmelisiniz.");

        RuleFor(x => x.RandevuTarihi)
            .GreaterThan(DateTime.Today).WithMessage("Randevu tarihi bugünden sonra olmalıdır.");

        RuleFor(x => x.RandevuSaati)
            .Must(s => s >= TimeSpan.FromHours(9) && s <= TimeSpan.FromHours(17))
            .WithMessage("Randevu saati 09:00 - 17:00 arasında olmalıdır.");
    }
}
