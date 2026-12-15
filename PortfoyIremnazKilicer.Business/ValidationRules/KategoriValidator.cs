using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    public class KategoriValidator : AbstractValidator<KategoriDTO>
    {
        public KategoriValidator()
        {
            RuleFor(x => x.Ad)
                .NotEmpty().WithMessage("Kategori adı boş olamaz.")
                .MaximumLength(100).WithMessage("Kategori adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Aciklama).MaximumLength(300).WithMessage("Açıklama en fazla 300 karakter olabilir.");

            RuleFor(x => x.SiraNo)
                .GreaterThanOrEqualTo(0).WithMessage("Sıra numarası negatif olamaz.");
        }
    }
}
