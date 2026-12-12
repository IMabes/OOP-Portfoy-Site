using PortfoyIremnazKilicer.Core.Abstract;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 5: IletisimMesajlari — Sitedeki "Bana Yaz" formundan gelen mesajlar.
    /// Gönderilme zamanı BaseEntity.OlusturmaTarihi'nden gelir.
    /// </summary>
    public class IletisimMesaji : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Konu { get; set; }
        public string Mesaj { get; set; }
        public bool OkunduMu { get; set; }
    }
}
