using System;
using System.Collections.Generic;
using System.Web.UI;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ltlKullanici.Text = Session[AdminSayfaTabani.SessionAnahtari] as string;
        }

        /// <summary>
        /// PreRender: Sayfa HTML'e çevrilmeden hemen önce, yani buton olaylarından SONRA çalışır.
        /// Rozeti burada hesaplıyoruz: Mesajlar sayfasında "okundu" ya da "sil" yapılınca
        /// sayı aynı istekte güncel görünür (Page_Load'da hesaplasaydık bir önceki sayı kalırdı).
        /// </summary>
        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Menüdeki "okunmamış mesaj" rozeti. Say() -> SQL COUNT, mesajlar belleğe çekilmez.
            int okunmamis;
            using (IIletisimService servis = new IletisimManager())
            {
                okunmamis = servis.OkunmamisSayisi();
            }
            lblOkunmamis.Visible = okunmamis > 0;
            lblOkunmamis.Text = okunmamis.ToString();
        }

        /// <summary>
        /// Sayfalar işlem sonucunu buraya gönderir (AdminSayfaTabani.Bildir üzerinden).
        /// public: Content sayfaları Master'ın bu metoduna erişebilsin diye.
        /// </summary>
        public void MesajGoster(IslemSonucu sonuc)
        {
            pnlMesaj.Visible = true;
            pnlMesaj.CssClass = sonuc.Basarili ? "uyari uyari-basari" : "uyari uyari-hata";
            ltlMesaj.Text = sonuc.Mesaj;
            rptHatalar.DataSource = sonuc.Hatalar ?? new List<string>();
            rptHatalar.DataBind();
        }

        protected void lnkCikis_Click(object sender, EventArgs e)
        {
            // Oturumdaki tüm veriyi siler ve oturumu sonlandırır.
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Admin/Giris.aspx");
        }
    }
}
