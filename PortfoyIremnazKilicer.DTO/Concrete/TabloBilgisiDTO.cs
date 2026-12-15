using System.Collections.Generic;

namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Yönetim panelindeki "Veritabanı Modeli" sayfası için: Bir tablonun adı, kayıt sayısı ve kolonları.
    /// Veriler doğrudan SQL Server'ın kendi şema bilgisinden (INFORMATION_SCHEMA) okunur.
    /// </summary>
    public class TabloBilgisiDTO
    {
        public string TabloAdi { get; set; }
        public int KayitSayisi { get; set; }
        public List<KolonBilgisiDTO> Kolonlar { get; set; } = new List<KolonBilgisiDTO>();
    }

    public class KolonBilgisiDTO
    {
        public string KolonAdi { get; set; }
        public string VeriTipi { get; set; }      // Örn: nvarchar(150), int, datetime
        public bool BosOlabilir { get; set; }
        public string Anahtar { get; set; }       // "PK", "FK" veya boş
    }
}
