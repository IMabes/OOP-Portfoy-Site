using System;
using System.Diagnostics;
using System.Web;

namespace PortfoyIremnazKilicer.UI
{
    /// <summary>
    /// Global.asax: Uygulama genelindeki olayları (başlangıç, yakalanmamış hata) yakalar.
    /// </summary>
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Şu an başlangıçta yapılacak bir iş yok.
            // Veritabanı ilk sorguda PortfoyInitializer tarafından otomatik oluşturulur.
        }

        /// <summary>
        /// Son savunma hattı: Business'taki try-catch'lerin yakalayamadığı bir hata olursa
        /// (örn. sayfa kodunda bir hata) burada kaydedilir. Kullanıcı Web.config'teki
        /// customErrors ayarıyla Hata.aspx'e yönlendirilir.
        /// </summary>
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception hata = Server.GetLastError();
            if (hata != null)
            {
                Trace.TraceError("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] Yakalanmamış hata: " + hata);
            }
        }
    }
}
