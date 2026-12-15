using System;

namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Galeri kaydının ekrana giden hali.
    /// Entity'den farkı: GorselVarMi ve TarihMetni ekran için hesaplanır; OlusturmaTarihi yok.
    /// </summary>
    public class GaleriDTO
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string GorselYolu { get; set; }
        public string Tur { get; set; }
        public DateTime Tarih { get; set; }
        public int SiraNo { get; set; }
        public bool AktifMi { get; set; }

        public bool GorselVarMi
        {
            get { return !string.IsNullOrWhiteSpace(GorselYolu); }
        }

        // "Ekim 2026" (ay adları Web.config'teki tr-TR kültüründen gelir).
        public string TarihMetni
        {
            get { return Tarih.ToString("MMMM yyyy"); }
        }
    }
}
