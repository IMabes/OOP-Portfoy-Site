using System.Linq;
using FluentValidation.Results;
using PortfoyIremnazKilicer.Core.Concrete;

namespace PortfoyIremnazKilicer.Business.Helpers
{
    /// <summary>
    /// FluentValidation sonucunu bizim IslemSonucu nesnemize çevirir.
    /// Her serviste aynı 3 satırı tekrar yazmamak için tek yerde.
    /// </summary>
    public static class ValidationYardimcisi
    {
        public static IslemSonucu HataSonucu(ValidationResult sonuc)
        {
            return IslemSonucu.Hata(
                Mesajlar.ValidationHatasi,
                sonuc.Errors.Select(e => e.ErrorMessage).ToList());
        }
    }
}
