using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    public class HakkimdaValidator : AbstractValidator<HakkimdaDTO>
    {
        public HakkimdaValidator()
        {
            RuleFor(x => x.AdSoyad)
                .NotEmpty().WithMessage("Ad soyad boş olamaz.")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş olamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.Unvan).MaximumLength(150).WithMessage("Unvan en fazla 150 karakter olabilir.");
            RuleFor(x => x.KisaBio).MaximumLength(300).WithMessage("Kısa bio en fazla 300 karakter olabilir.");
            RuleFor(x => x.Detay).MaximumLength(4000).WithMessage("Detay en fazla 4000 karakter olabilir.");
            RuleFor(x => x.YeteneklerMetni).MaximumLength(2000).WithMessage("Yetenekler en fazla 2000 karakter olabilir.");
            RuleFor(x => x.DeneyimlerMetni).MaximumLength(3000).WithMessage("Deneyimler en fazla 3000 karakter olabilir.");

            // Her deneyim satırı "Tarih | Pozisyon | Kurum" biçiminde olmalı (3 parça).
            RuleFor(x => x.DeneyimlerMetni)
                .Must(DeneyimBicimiDogruMu).WithMessage("Her deneyim satırı 'Tarih | Pozisyon | Kurum' biçiminde olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.DeneyimlerMetni));

            // GNO 0.00 ile 4.00 arasında olmalı (sadece girildiyse).
            RuleFor(x => x.Gno)
                .InclusiveBetween(0m, 4m).WithMessage("GNO 0.00 ile 4.00 arasında olmalı.")
                .When(x => x.Gno.HasValue);

            // Sosyal linkler: Boş bırakılabilir, doluysa geçerli URL olmalı.
            RuleFor(x => x.GithubUrl).Must(KuralYardimcisi.GecerliUrlMi).WithMessage("GitHub adresi geçerli bir URL olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.GithubUrl));
            RuleFor(x => x.LinkedinUrl).Must(KuralYardimcisi.GecerliUrlMi).WithMessage("LinkedIn adresi geçerli bir URL olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.LinkedinUrl));
            RuleFor(x => x.InstagramUrl).Must(KuralYardimcisi.GecerliUrlMi).WithMessage("Instagram adresi geçerli bir URL olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.InstagramUrl));
            RuleFor(x => x.TryHackMeUrl).Must(KuralYardimcisi.GecerliUrlMi).WithMessage("TryHackMe adresi geçerli bir URL olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.TryHackMeUrl));
        }

        private static bool DeneyimBicimiDogruMu(string metin)
        {
            foreach (string satir in metin.Split('\n'))
            {
                if (satir.Trim().Length > 0 && satir.Split('|').Length != 3)
                    return false;
            }
            return true;
        }
    }
}
