using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    public class AdminGirisValidator : AbstractValidator<AdminGirisDTO>
    {
        public AdminGirisValidator()
        {
            RuleFor(x => x.KullaniciAdi).NotEmpty().WithMessage("Kullanıcı adı boş olamaz.");
            RuleFor(x => x.Sifre).NotEmpty().WithMessage("Şifre boş olamaz.");
        }
    }
}
