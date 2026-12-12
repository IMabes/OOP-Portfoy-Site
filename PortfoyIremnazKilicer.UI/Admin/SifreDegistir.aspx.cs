using System;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class SifreDegistir : AdminSayfaTabani
    {
        protected void btnDegistir_Click(object sender, EventArgs e)
        {
            // "İki şifre aynı mı" kontrolü bir form (arayüz) kontrolüdür; iş kuralı değildir.
            // Bu yüzden Business'a gitmeden burada yapıyoruz.
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                Bildir(IslemSonucu.Hata("Yeni şifreler birbiriyle aynı değil."));
                return;
            }

            using (IAdminService servis = new AdminManager())
            {
                Bildir(servis.SifreDegistir(AktifKullanici, txtEskiSifre.Text, txtYeniSifre.Text));
            }
        }
    }
}
