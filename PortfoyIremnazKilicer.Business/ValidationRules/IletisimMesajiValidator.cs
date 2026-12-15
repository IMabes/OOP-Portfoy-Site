using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    /// <summary>
    /// Ziyaretçinin doldurduğu "Bana Yaz" formu. Dışarıdan gelen veri olduğu için
    /// en sıkı kontroller burada: boş mesaj, sahte e-posta, aşırı uzun metin (spam) engellenir.
    /// </summary>
    public class IletisimMesajiValidator : AbstractValidator<IletisimMesajiDTO>
    {
        public IletisimMesajiValidator()
        {
            RuleFor(x => x.AdSoyad)
                .NotEmpty().WithMessage("Adınızı yazın.")
                .MinimumLength(3).WithMessage("Ad soyad en az 3 karakter olmalı.")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresinizi yazın.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.Konu)
                .NotEmpty().WithMessage("Konu boş olamaz.")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir.");

            RuleFor(x => x.Mesaj)
                .NotEmpty().WithMessage("Mesaj boş olamaz.")
                .MinimumLength(10).WithMessage("Mesaj en az 10 karakter olmalı.")
                .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");
        }
    }
}
