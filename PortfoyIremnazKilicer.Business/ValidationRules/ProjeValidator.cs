using FluentValidation;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    /// <summary>
    /// FluentValidation: Kuralları okunabilir, zincirleme bir dille yazarız.
    /// AbstractValidator&lt;T&gt; -> T tipindeki nesneyi doğrulayan sınıf.
    ///
    /// Neden DTO'yu doğruluyoruz? Formdan gelen veri DTO'dur; Entity'ye
    /// çevrilmeden ÖNCE kontrol edilir, hatalı veri veritabanına hiç ulaşmaz.
    /// Kolon uzunlukları Data katmanındaki Fluent API ayarlarıyla aynı tutuldu.
    /// </summary>
    public class ProjeValidator : AbstractValidator<ProjeDTO>
    {
        public ProjeValidator()
        {
            RuleFor(x => x.Baslik)
                .NotEmpty().WithMessage("Proje başlığı boş olamaz.")
                .MaximumLength(150).WithMessage("Proje başlığı en fazla 150 karakter olabilir.");

            RuleFor(x => x.Aciklama)
                .NotEmpty().WithMessage("Proje açıklaması boş olamaz.")
                .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");

            RuleFor(x => x.Teknolojiler).MaximumLength(300).WithMessage("Teknolojiler en fazla 300 karakter olabilir.");
            RuleFor(x => x.Rol).MaximumLength(150).WithMessage("Rol en fazla 150 karakter olabilir.");
            RuleFor(x => x.Durum).MaximumLength(50).WithMessage("Durum en fazla 50 karakter olabilir.");

            RuleFor(x => x.KategoriId)
                .GreaterThan(0).WithMessage("Lütfen bir kategori seçin.");

            RuleFor(x => x.SiraNo)
                .GreaterThanOrEqualTo(0).WithMessage("Sıra numarası negatif olamaz.");

            // When: Kural sadece link doldurulmuşsa çalışır (link zorunlu değil).
            RuleFor(x => x.Link)
                .MaximumLength(250).WithMessage("Link en fazla 250 karakter olabilir.")
                .Must(KuralYardimcisi.GecerliUrlMi).WithMessage("Link http:// veya https:// ile başlayan geçerli bir adres olmalı.")
                .When(x => !string.IsNullOrWhiteSpace(x.Link));
        }
    }
}
