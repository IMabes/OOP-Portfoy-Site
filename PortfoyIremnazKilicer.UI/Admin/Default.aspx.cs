using System;
using System.Collections.Generic;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    /// <summary>
    /// Panel özet sayfası. Sınıf adı "PanelAnaSayfa": Sitedeki "Default" sınıfıyla karışmasın diye.
    /// </summary>
    public partial class PanelAnaSayfa : AdminSayfaTabani
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            using (IProjeService projeServisi = new ProjeManager())
                ltlProje.Text = Say(projeServisi.GetirTumu(false).Veri);

            using (IKategoriService kategoriServisi = new KategoriManager())
                ltlKategori.Text = Say(kategoriServisi.GetirTumu(false).Veri);

            using (IGaleriService galeriServisi = new GaleriManager())
                ltlGaleri.Text = Say(galeriServisi.GetirTumu(false).Veri);

            using (IIletisimService iletisimServisi = new IletisimManager())
                ltlMesaj.Text = iletisimServisi.OkunmamisSayisi().ToString();
        }

        // Servis hata verdiyse Veri null olur; sayfa çökmesin diye "-" yazarız.
        private static string Say<T>(List<T> liste)
        {
            return liste == null ? "-" : liste.Count.ToString();
        }
    }
}
