using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 6: AdminKullanicilar — Yönetim paneline giriş yapacak kullanıcı.
    /// Şifre ASLA düz metin saklanmaz; sadece SHA-256 hash'i saklanır.
    /// </summary>
    public class AdminKullanici : BaseEntity
    {
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }
    }
}
