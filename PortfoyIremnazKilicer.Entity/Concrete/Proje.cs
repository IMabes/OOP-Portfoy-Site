using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 3: Projeler — Portfolyodaki projeler. Her proje bir kategoriye bağlıdır.
    /// </summary>
    public class Proje : BaseEntity
    {
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string Teknolojiler { get; set; }   // Virgülle ayrılmış: "ESP32, MQTT, FastAPI"
        public string Rol { get; set; }
        public string Durum { get; set; }          // "Tamamlandı" / "Devam ediyor"
        public string Link { get; set; }
        public int SiraNo { get; set; }

        // Foreign Key (yabancı anahtar): Kategoriler tablosundaki Id.
        public int KategoriId { get; set; }

        // Navigation property: Kod içinden proje.Kategori.Ad yazabilmek için.
        public virtual Kategori Kategori { get; set; }
    }
}
