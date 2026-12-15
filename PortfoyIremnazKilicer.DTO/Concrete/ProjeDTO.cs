using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Projenin ekrana giden hali.
    /// Entity'den farkı:
    ///  - Entity'de "Kategori" nesnesi (navigation) var; burada sadece KategoriAdi metni var (JOIN ile doldurulur).
    ///  - Entity'de OlusturmaTarihi var; burada yok.
    ///  - TeknolojiListesi ve LinkVarMi sadece ekran için hesaplanan alanlar; veritabanında karşılıkları yok.
    /// </summary>
    public class ProjeDTO
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string Teknolojiler { get; set; }
        public string Rol { get; set; }
        public string Durum { get; set; }
        public string Link { get; set; }
        public int SiraNo { get; set; }
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; }
        public bool AktifMi { get; set; }

        // "ESP32, MQTT, FastAPI" -> ["ESP32","MQTT","FastAPI"]: sayfada her biri ayrı etiket olarak basılır.
        public List<string> TeknolojiListesi
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Teknolojiler))
                    return new List<string>();

                return Teknolojiler
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .ToList();
            }
        }

        // Link boşsa sayfada "Projeyi incele" bağlantısı hiç basılmaz.
        public bool LinkVarMi
        {
            get { return !string.IsNullOrWhiteSpace(Link); }
        }
    }
}
