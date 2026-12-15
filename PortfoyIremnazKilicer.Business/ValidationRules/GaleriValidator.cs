using System;
using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    public class GaleriValidator : AbstractValidator<GaleriDTO>
    {
        public GaleriValidator()
        {
            RuleFor(x => x.Baslik)
                .NotEmpty().WithMessage("Başlık boş olamaz.")
                .MaximumLength(200).WithMessage("Başlık en fazla 200 karakter olabilir.");

            RuleFor(x => x.Aciklama).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

            RuleFor(x => x.Tur)
                .NotEmpty().WithMessage("Tür seçin.")
                .Must(t => t == "Sertifika" || t == "Etkinlik" || t == "Proje").WithMessage("Tür Sertifika, Etkinlik veya Proje olmalı.");

            RuleFor(x => x.Tarih)
                .GreaterThan(new DateTime(2000, 1, 1)).WithMessage("Geçerli bir tarih girin.")
                .LessThanOrEqualTo(x => DateTime.Now.AddYears(1)).WithMessage("Tarih çok ileri bir tarih olamaz.");

            // Görsel yolu sadece kendi galeri klasörümüzü gösterebilir (dışarıdan adres verilemez).
            RuleFor(x => x.GorselYolu)
                .Must(KuralYardimcisi.GaleriYoluMu).WithMessage("Görsel yolu /Content/galeri/ ile başlamalı ve .jpg, .png veya .webp olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.GorselYolu));
        }
    }
}
