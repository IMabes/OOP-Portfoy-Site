namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Kategori'nin ekrana giden hali.
    /// Entity'den farkı: Projeler listesi (navigation) YOK, onun yerine sadece ProjeSayisi var.
    /// Ekranda "IoT ve Donanım (3)" yazmak için tüm projeleri taşımaya gerek yok; SQL'de COUNT ile hesaplanır.
    /// </summary>
    public class KategoriDTO
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public int SiraNo { get; set; }
        public int ProjeSayisi { get; set; }
        public bool AktifMi { get; set; }
    }
}
