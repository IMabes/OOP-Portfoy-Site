using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI
{
    /// <summary>
    /// Master sayfanın arka plan kodu: Logo, yıl ve sosyal medya linklerini doldurur.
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
                LinkAyarla(hlGithub, null);
                LinkAyarla(hlLinkedin, null);
                LinkAyarla(hlInstagram, null);
                LinkAyarla(hlTryHackMe, null);
                return;
            }

            HakkimdaDTO h = sonuc.Veri;
            ltlLogoAd.Text = h.AdSoyad;
            ltlAltAd.Text = h.AdSoyad;
            LinkAyarla(hlGithub, h.GithubUrl);
            LinkAyarla(hlLinkedin, h.LinkedinUrl);
            LinkAyarla(hlInstagram, h.InstagramUrl);
            LinkAyarla(hlTryHackMe, h.TryHackMeUrl);
        }

        // Link boşsa butonu gizle; doluysa adresi ata. Aynı 3 satırı 4 kez yazmamak için.
        private static void LinkAyarla(HyperLink link, string url)
        {
            link.Visible = !string.IsNullOrWhiteSpace(url);
            link.NavigateUrl = url;
        }
    }
}
