using System;
using System.Collections.Generic;
using System.Text;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class VeritabaniModeli : AdminSayfaTabani
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            using (IVeritabaniModeliService servis = new VeritabaniModeliManager())
            {
                ltlBaglanti.Text = servis.BaglantiBilgisi();

                IslemSonucu<List<TabloBilgisiDTO>> sonuc = servis.TablolariGetir();
                if (!sonuc.Basarili)
                {
                    Bildir(sonuc);
                    return;
                }
                ltlTabloSayisi.Text = sonuc.Veri.Count.ToString();
                rptTablolar.DataSource = sonuc.Veri;
                rptTablolar.DataBind();
            }
        }

        protected void btnEdmx_Click(object sender, EventArgs e)
        {
            IslemSonucu<string> sonuc;
            using (IVeritabaniModeliService servis = new VeritabaniModeliManager())
            {
                sonuc = servis.EdmxUret();
            }

            if (!sonuc.Basarili)
            {
                Bildir(sonuc);
                return;
            }

            // Dosyayı tarayıcıya "indirme" olarak gönder.
            Response.Clear();
            Response.ContentType = "application/xml";
            Response.AddHeader("Content-Disposition", "attachment; filename=PortfoyModel.edmx");
            Response.BinaryWrite(Encoding.UTF8.GetBytes(sonuc.Veri));
            Response.Flush();
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
