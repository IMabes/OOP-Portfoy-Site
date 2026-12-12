using System;
using System.IO;
using System.Linq;

namespace PortfoyIremnazKilicer.Business.ValidationRules
{
    /// <summary>
    /// Birden çok yerde kullanılan özel kurallar.
    /// </summary>
    public static class KuralYardimcisi
    {
        // İzin verilen görsel uzantıları (beyaz liste). .exe, .aspx gibi dosyalar yüklenemez.
        public static readonly string[] GorselUzantilari = { ".jpg", ".jpeg", ".png", ".webp" };

        // Uri.TryCreate: .NET'in kendi URL ayrıştırıcısı. Sadece http/https kabul ediyoruz;
        // "javascript:..." gibi zararlı linklerin sayfaya basılmasını engeller (XSS önlemi).
        public static bool GecerliUrlMi(string url)
        {
            Uri sonuc;
            return Uri.TryCreate(url, UriKind.Absolute, out sonuc)
                   && (sonuc.Scheme == Uri.UriSchemeHttp || sonuc.Scheme == Uri.UriSchemeHttps);
        }

        public static bool GorselUzantisiMi(string dosyaAdi)
        {
            string uzanti = Path.GetExtension(dosyaAdi ?? "").ToLowerInvariant();
            return GorselUzantilari.Contains(uzanti);
        }

        public static bool GaleriYoluMu(string yol)
        {
            return yol.StartsWith("/Content/galeri/", StringComparison.OrdinalIgnoreCase)
                   && !yol.Contains("..")
                   && GorselUzantisiMi(yol);
        }
    }
}
