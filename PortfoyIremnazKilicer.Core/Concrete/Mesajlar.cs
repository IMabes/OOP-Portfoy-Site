namespace PortfoyIremnazKilicer.Core.Concrete
{
    /// <summary>
    /// Kullanıcıya gösterilecek ortak mesajlar tek yerde.
    /// Neden? Aynı metni 10 farklı sayfada yazmak yerine buradan çekeriz;
    /// değiştirmek gerekirse tek satırı değiştiririz.
    /// const: derleme anında sabittir, değiştirilemez.
    /// </summary>
    public static class Mesajlar
    {
        public const string EklemeBasarili = "Kayıt başarıyla eklendi.";
        public const string GuncellemeBasarili = "Kayıt başarıyla güncellendi.";
        public const string SilmeBasarili = "Kayıt başarıyla silindi.";
        public const string KayitBulunamadi = "Kayıt bulunamadı.";
        public const string ValidationHatasi = "Lütfen formdaki hataları düzeltin.";
        public const string BeklenmeyenHata = "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.";
        public const string MesajGonderildi = "Mesajınız iletildi, teşekkürler!";
        public const string GirisHatali = "Kullanıcı adı veya şifre hatalı.";
    }
}
