using System;
using System.Web.UI;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    /// <summary>
    /// Giriş sayfası. AdminSayfaTabani'ndan MİRAS ALMAZ (alsaydı giriş yapmamış kullanıcıyı
    /// sürekli kendine yönlendirirdi: sonsuz döngü). Bu yüzden normal Page'den türer.
    /// </summary>
    public partial class Giris : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Zaten giriş yapılmışsa doğrudan panele gönder.
            if (!IsPostBack && Session[AdminSayfaTabani.SessionAnahtari] != null)
                Response.Redirect("~/Admin/Default.aspx");
        }

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            AdminGirisDTO dto = new AdminGirisDTO
            {
                KullaniciAdi = txtKullaniciAdi.Text,
                Sifre = txtSifre.Text
            };

            IslemSonucu<string> sonuc;
            using (IAdminService servis = new AdminManager())
            {
                sonuc = servis.GirisYap(dto);
            }

            if (!sonuc.Basarili)
            {
                pnlHata.Visible = true;
                ltlHata.Text = sonuc.Mesaj;
                return;
            }

            // Session: Sunucuda, bu tarayıcıya özel saklanan veri.
            // Tarayıcıda sadece rastgele bir oturum kimliği (çerez) durur; kullanıcı adı oraya yazılmaz.
            Session[AdminSayfaTabani.SessionAnahtari] = sonuc.Veri;
            Response.Redirect("~/Admin/Default.aspx");
        }
    }
}
