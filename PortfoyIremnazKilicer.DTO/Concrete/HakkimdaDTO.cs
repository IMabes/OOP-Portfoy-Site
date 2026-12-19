using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Hakkımda bilgilerinin EKRANA giden hali.
    ///
    /// Entity (Hakkimda) ile AYNI DEĞİL:
    ///  - Entity'de olan OlusturmaTarihi, AktifMi burada yok (ekranda gerekmiyor).
    ///  - Burada olan YetenekGruplari, DeneyimListesi, BasHarfler Entity'de yok:
    ///    Business katmanı veritabanındaki düz metni ekranda kullanılacak listelere çevirir.
    /// </summary>
    public class HakkimdaDTO
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Unvan { get; set; }
        public string KisaBio { get; set; }
        public string Detay { get; set; }
        public string Okul { get; set; }
        public string Bolum { get; set; }
        public string Sinif { get; set; }
        public decimal? Gno { get; set; }
        public string Sehir { get; set; }
        public string Email { get; set; }
        public string FotografYolu { get; set; }
        public string GithubUrl { get; set; }
        public string LinkedinUrl { get; set; }
        public string InstagramUrl { get; set; }
        public string TryHackMeUrl { get; set; }

        // Yönetim panelindeki düzenleme formu için ham metinler.
        public string YeteneklerMetni { get; set; }
        public string DeneyimlerMetni { get; set; }

        // Sitede gösterilecek, işlenmiş listeler (Business doldurur).
        public List<YetenekGrubuDTO> YetenekGruplari { get; set; } = new List<YetenekGrubuDTO>();
        public List<DeneyimSatiriDTO> DeneyimListesi { get; set; } = new List<DeneyimSatiriDTO>();

        // "İremnaz Kılıçer" -> "İK" (fotoğraf yoksa profil dairesinde gösterilir).
        public string BasHarfler
        {
            get
            {
                if (string.IsNullOrWhiteSpace(AdSoyad))
                    return "?";
                return string.Concat(AdSoyad
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Take(2)
                    .Select(k => char.ToUpper(k[0])));
            }
        }
    }

    /// <summary>"Güvenlik: CTF, OSINT" satırının işlenmiş hali.</summary>
    public class YetenekGrubuDTO
    {
        public string Baslik { get; set; }
        public List<string> Etiketler { get; set; } = new List<string>();
    }

    /// <summary>"Tarih | Pozisyon | Kurum" satırının işlenmiş hali.</summary>
    public class DeneyimSatiriDTO
    {
        public string Tarih { get; set; }
        public string Pozisyon { get; set; }
        public string Kurum { get; set; }
        public string Tur { get; set; }
        public string Aciklama { get; set; }

        public bool DevamEdiyorMu
        {
            get { return Tarih != null && Tarih.IndexOf("Devam", StringComparison.OrdinalIgnoreCase) >= 0; }
        }
    }
}
