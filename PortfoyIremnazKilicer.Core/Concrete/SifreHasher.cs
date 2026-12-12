using System.Security.Cryptography;
using System.Text;

namespace PortfoyIremnazKilicer.Core.Concrete
{
    /// <summary>
    /// Şifreyi SHA-256 ile hash'ler (tek yönlü özet).
    /// Hash geri çevrilemez: "Admin123!" -> "3b61..." olur ama tersi yapılamaz.
    /// Girişte kullanıcının yazdığı şifre tekrar hash'lenir ve veritabanındaki hash ile karşılaştırılır.
    ///
    /// Core'da olmasının nedeni: .NET'in kendi kütüphanesini kullanır, EF/ASP.NET'e bağlı değildir.
    /// Hem Data (başlangıç verisi) hem Business (giriş kontrolü) bunu kullanır.
    /// </summary>
    public static class SifreHasher
    {
        public static string Hashle(string sifre)
        {
            // using: SHA256 nesnesi IDisposable'dır, iş bitince kaynakları serbest bırakılır.
            using (SHA256 sha = SHA256.Create())
            {
                byte[] baytlar = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));

                // Baytları "3b61..." gibi okunabilir hex metne çevir.
                StringBuilder sb = new StringBuilder();
                foreach (byte b in baytlar)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static bool Dogrula(string girilenSifre, string kayitliHash)
        {
            return Hashle(girilenSifre) == kayitliHash;
        }
    }
}
