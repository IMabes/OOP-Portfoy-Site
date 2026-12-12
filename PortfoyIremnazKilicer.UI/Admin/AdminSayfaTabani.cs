using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Core.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    /// <summary>
    /// Tüm yönetim paneli sayfalarının TEMEL (abstract) sınıfı.
    /// Her admin sayfası "Page" yerine bundan miras alır:  public partial class Projeler : AdminSayfaTabani
    ///
    /// Faydası (Kalıtım / Inheritance): Giriş kontrolü ve CSRF koruması 10 sayfaya ayrı ayrı yazılmaz;
    /// burada bir kez yazılır, hepsi otomatik kazanır. Yeni bir admin sayfası eklenirse onu da unutmayız.
    /// </summary>
    public abstract class AdminSayfaTabani : Page
    {
        // Session anahtarı tek yerde: Yazım hatası riskini kaldırır.
        public const string SessionAnahtari = "AdminKullanici";

        protected string AktifKullanici
        {
            get { return Session[SessionAnahtari] as string; }
        }

        /// <summary>
        /// OnInit: Sayfa yaşam döngüsünün EN BAŞI (Page_Load'dan önce).
        /// Kontrolü burada yapıyoruz ki giriş yapılmamışsa sayfanın hiçbir kodu çalışmasın.
        /// </summary>
        protected override void OnInit(EventArgs e)
        {
            if (string.IsNullOrEmpty(AktifKullanici))
            {
                // true: Sayfanın geri kalanının çalışmasını hemen durdurur.
                Response.Redirect("~/Admin/Giris.aspx", true);
            }

            // CSRF (Siteler arası istek sahteciliği) koruması:
            // ViewState bu kullanıcının oturumuna bağlanır. Başka bir siteden hazırlanmış sahte
            // bir form gönderilirse ViewState doğrulanamaz ve istek reddedilir.
            ViewStateUserKey = Session.SessionID;

            base.OnInit(e);
        }

        /// <summary>
        /// İşlem sonucunu Admin.Master'daki ortak mesaj kutusunda gösterir.
        /// </summary>
        protected void Bildir(IslemSonucu sonuc)
        {
            AdminMaster master = Master as AdminMaster;
            if (master != null)
                master.MesajGoster(sonuc);
        }

        // ---- Formlardaki metinleri sayıya / tarihe çeviren yardımcılar ----
        // TryParse: Hatalı girişte exception fırlatmaz, false döner (try-catch'ten daha ucuz).

        protected static int SayiOku(string metin, int varsayilan = 0)
        {
            int sonuc;
            return int.TryParse(metin, out sonuc) ? sonuc : varsayilan;
        }

        // <input type="date"> tarayıcıdan her zaman "yyyy-MM-dd" biçiminde gelir.
        protected static DateTime? TarihOku(string metin)
        {
            DateTime sonuc;
            if (DateTime.TryParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out sonuc))
                return sonuc;
            return null;
        }

        protected static string TarihYaz(DateTime? tarih)
        {
            return tarih.HasValue ? tarih.Value.ToString("yyyy-MM-dd") : "";
        }

        // DropDownList'te bir değeri seçili yapar. Listede olmayan bir değer gelirse
        // "SelectedValue" hata fırlatırdı; önce FindByValue ile var mı diye bakıyoruz.
        protected static void SeciliYap(DropDownList liste, string deger)
        {
            ListItem oge = liste.Items.FindByValue(deger ?? "");
            if (oge != null)
            {
                liste.ClearSelection();
                oge.Selected = true;
            }
        }
    }
}
