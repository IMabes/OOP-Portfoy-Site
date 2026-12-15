namespace PortfoyIremnazKilicer.DTO.Concrete
{
    /// <summary>
    /// Giriş formundan gelen bilgiler.
    /// Entity ile DTO'nun neden ayrı olduğunun en net örneği:
    ///   AdminKullanici (Entity)  -> KullaniciAdi + SifreHash   (veritabanında saklanan)
    ///   AdminGirisDTO  (DTO)     -> KullaniciAdi + Sifre       (formdan gelen düz şifre)
    /// Düz şifre hiçbir zaman veritabanına, hash hiçbir zaman ekrana gitmez.
    /// </summary>
    public class AdminGirisDTO
    {
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
    }
}
