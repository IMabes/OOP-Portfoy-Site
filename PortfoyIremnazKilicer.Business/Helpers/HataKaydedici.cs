using System;
using System.Diagnostics;

namespace PortfoyIremnazKilicer.Business.Helpers
{
    /// <summary>
    /// Yakalanan hataların teknik detayını kaydeder.
    /// Kullanıcıya "Beklenmeyen bir hata oluştu" gibi sade bir mesaj gösterilir,
    /// gerçek hata (ex.ToString()) ise geliştirici için buraya yazılır.
    /// Trace: Visual Studio'da çalışırken Output penceresinde görünür.
    /// Neden kullanıcıya göstermiyoruz? Hata detayı tablo/kolon adlarını ele verebilir (güvenlik).
    /// </summary>
    public static class HataKaydedici
    {
        public static void Kaydet(Exception ex, string nerede)
        {
            Trace.TraceError("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] "
                             + nerede + " -> " + ex);
        }
    }
}
