using System.Collections.Generic;

namespace PortfoyIremnazKilicer.Core.Concrete
{
    /// <summary>
    /// Bir işlemin (ekle, güncelle, sil, mesaj gönder...) sonucunu arayüze taşıyan sınıf.
    ///
    /// Neden? Business katmanı try-catch ile hatayı yakalar ve hatayı UI'a "fırlatmak"
    /// yerine bu nesneyi döner. UI sadece Basarili'ya bakıp ekrana Mesaj'ı yazar.
    /// Böylece kullanıcı sarı hata ekranı (YSOD) görmez.
    /// </summary>
    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }

        // Validation (FluentValidation) hataları burada listelenir.
        public List<string> Hatalar { get; set; } = new List<string>();

        // Kısa yoldan nesne oluşturmak için yardımcı (static) metotlar.
        public static IslemSonucu Basari(string mesaj)
        {
            return new IslemSonucu { Basarili = true, Mesaj = mesaj };
        }

        public static IslemSonucu Hata(string mesaj)
        {
            return new IslemSonucu { Basarili = false, Mesaj = mesaj };
        }

        public static IslemSonucu Hata(string mesaj, List<string> hatalar)
        {
            return new IslemSonucu { Basarili = false, Mesaj = mesaj, Hatalar = hatalar };
        }
    }

    /// <summary>
    /// Geriye veri de dönen işlemler için (ör. listeleme). Veri: dönen liste veya nesne.
    /// IslemSonucu'nu miras alır, sadece Veri alanını ekler.
    /// </summary>
    public class IslemSonucu<T> : IslemSonucu
    {
        public T Veri { get; set; }

        public static IslemSonucu<T> Basari(T veri, string mesaj = "")
        {
            return new IslemSonucu<T> { Basarili = true, Veri = veri, Mesaj = mesaj };
        }

        public static new IslemSonucu<T> Hata(string mesaj)
        {
            return new IslemSonucu<T> { Basarili = false, Mesaj = mesaj };
        }
    }
}
