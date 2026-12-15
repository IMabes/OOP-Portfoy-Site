using System;
using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 4: Galeri — Sertifikalar, etkinlik ve proje görselleri.
    /// GorselYolu boş olabilir (görseli olmayan sertifika kaydı).
    /// </summary>
    public class Galeri : BaseEntity
    {
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string GorselYolu { get; set; }     // Örn: /Content/galeri/ctf.jpg
        public string Tur { get; set; }            // "Sertifika", "Etkinlik", "Proje"
        public DateTime Tarih { get; set; }
        public int SiraNo { get; set; }
    }
}
