using System;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class Mesajlar : AdminSayfaTabani
    {
        // Sayfa ömrü boyunca tek servis (ve tek veritabanı bağlantısı). Interface tipinde alan, somut nesne.
        private readonly IIletisimService _servis = new IletisimManager();

        // Sayfa yaşam döngüsünün SONU: Servisi Dispose et -> Dal -> DbContext kapanır.
        protected override void OnUnload(EventArgs e)
        {
            _servis.Dispose();
            base.OnUnload(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            var sonuc = _servis.GetirTumu();
            if (!sonuc.Basarili) { Bildir(sonuc); return; }

            rptMesajlar.DataSource = sonuc.Veri;
            rptMesajlar.DataBind();
            pnlBos.Visible = sonuc.Veri.Count == 0;
        }

        protected void rptMesajlar_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = SayiOku(e.CommandArgument.ToString());

            if (e.CommandName == "Okundu")
                Bildir(_servis.OkunduIsaretle(id));
            else if (e.CommandName == "Sil")
                Bildir(_servis.Sil(id));

            ListeyiYukle();
        }
    }
}
