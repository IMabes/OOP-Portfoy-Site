using System;
using System.Web.UI;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI
{
    /// <summary>
    /// Master sayfanın arka plan kodu: Logo (baş harfler), yıl ve alt bilgideki adı doldurur.
    /// Sosyal medya linkleri ana sayfanın İletişim bölümünde gösterilir.
    /// </summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ltlYil.Text = DateTime.Now.Year.ToString();

            // UI, veritabanını bilmez: Sadece Business'taki servisi çağırır ve DTO alır.
            IslemSonucu<HakkimdaDTO> sonuc;
            using (IHakkimdaService servis = new HakkimdaManager())
            {
                sonuc = servis.Getir();
            }

            if (!sonuc.Basarili)
            {
                // Veri gelmezse site yine açılsın; sadece varsayılan değerler gösterilir.
                ltlLogoAd.Text = "Portfolyo";
                ltlAltAd.Text = "";
                return;
            }

            HakkimdaDTO h = sonuc.Veri;
            ltlLogoAd.Text = h.BasHarfler;   // "İremnaz Kılıçer" -> "İK"
            ltlAltAd.Text = h.AdSoyad;
        }
    }
}
