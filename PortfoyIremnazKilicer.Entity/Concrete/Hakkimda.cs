using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 1: Hakkimda — Kişisel bilgiler. Tabloda tek satır olması beklenir.
    /// Yetenekler ve deneyimler ayrı tablo açılmadan (tablo sayısı sınırı) metin olarak burada tutulur;
    /// Business katmanı bu metinleri ekranda gösterilecek listelere çevirir.
    /// BaseEntity'den Id, OlusturmaTarihi ve AktifMi miras gelir.
    /// </summary>
    public class Hakkimda : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Unvan { get; set; }
        public string KisaBio { get; set; }
        public string Detay { get; set; }
        public string Okul { get; set; }
        public string Bolum { get; set; }
        public string Sinif { get; set; }
        public decimal? Gno { get; set; }          // decimal? = boş bırakılabilir sayı
        public string Sehir { get; set; }
        public string Email { get; set; }
        public string FotografYolu { get; set; }

        // Her satır bir grup:  "Güvenlik: CTF, OSINT, Log Analizi"
        public string Yetenekler { get; set; }

        // Her satır bir deneyim:  "Eki 2025 - Devam ediyor | Siber Güvenlik Ekip Üyesi | MCBÜ XRLab"
        public string Deneyimler { get; set; }

        public string GithubUrl { get; set; }
        public string LinkedinUrl { get; set; }
        public string InstagramUrl { get; set; }
        public string TryHackMeUrl { get; set; }
    }
}
