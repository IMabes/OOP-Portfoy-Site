using System;

namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// "Bana Yaz" formundan gelen mesaj.
    /// Entity'den farkı: Entity'deki OlusturmaTarihi burada "Tarih" adını alır; AktifMi yoktur.
    /// Ziyaretçi formu doldururken Id, Tarih, OkunduMu göndermez; onları sistem doldurur.
    /// </summary>
    public class IletisimMesajiDTO
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Konu { get; set; }
        public string Mesaj { get; set; }
        public bool OkunduMu { get; set; }
        public DateTime Tarih { get; set; }
    }
}
