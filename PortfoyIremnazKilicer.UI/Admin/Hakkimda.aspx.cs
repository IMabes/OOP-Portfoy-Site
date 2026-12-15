using System;
using System.Globalization;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class Hakkimda : AdminSayfaTabani
    {
        // Sayfa ömrü boyunca tek servis (ve tek veritabanı bağlantısı). Interface tipinde alan, somut nesne.
        private readonly IHakkimdaService _servis = new HakkimdaManager();

        // Sayfa yaşam döngüsünün SONU: Servisi Dispose et -> Dal -> DbContext kapanır.
        protected override void OnUnload(EventArgs e)
        {
            _servis.Dispose();
            base.OnUnload(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                FormuDoldur();
        }

        private void FormuDoldur()
        {
            IslemSonucu<HakkimdaDTO> sonuc = _servis.Getir();
            if (!sonuc.Basarili) { Bildir(sonuc); return; }

            HakkimdaDTO h = sonuc.Veri;
            hfId.Value = h.Id.ToString();
            txtAdSoyad.Text = h.AdSoyad;
            txtEmail.Text = h.Email;
            txtUnvan.Text = h.Unvan;
            txtKisaBio.Text = h.KisaBio;
            txtDetay.Text = h.Detay;
            txtOkul.Text = h.Okul;
            txtBolum.Text = h.Bolum;
            txtSinif.Text = h.Sinif;
            txtGno.Text = h.Gno.HasValue ? h.Gno.Value.ToString("0.00") : "";
            txtSehir.Text = h.Sehir;
            txtFotograf.Text = h.FotografYolu;
            txtGithub.Text = h.GithubUrl;
            txtLinkedin.Text = h.LinkedinUrl;
            txtInstagram.Text = h.InstagramUrl;
            txtTryHackMe.Text = h.TryHackMeUrl;
            txtYetenekler.Text = h.YeteneklerMetni;
            txtDeneyimler.Text = h.DeneyimlerMetni;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            // GNO hem "3,45" hem "3.45" yazılabilsin: Virgülü noktaya çevirip
            // kültürden bağımsız (InvariantCulture) okuyoruz.
            decimal? gno = null;
            string gnoMetni = txtGno.Text.Trim().Replace(',', '.');
            if (gnoMetni.Length > 0)
            {
                decimal deger;
                if (!decimal.TryParse(gnoMetni, NumberStyles.Number, CultureInfo.InvariantCulture, out deger))
                {
                    Bildir(IslemSonucu.Hata("GNO sayı olmalı. Örnek: 3,45"));
                    return;
                }
                gno = deger;
            }

            HakkimdaDTO dto = new HakkimdaDTO
            {
                Id = SayiOku(hfId.Value),
                AdSoyad = txtAdSoyad.Text,
                Email = txtEmail.Text,
                Unvan = txtUnvan.Text,
                KisaBio = txtKisaBio.Text,
                Detay = txtDetay.Text,
                Okul = txtOkul.Text,
                Bolum = txtBolum.Text,
                Sinif = txtSinif.Text,
                Gno = gno,
                Sehir = txtSehir.Text,
                FotografYolu = txtFotograf.Text,
                GithubUrl = txtGithub.Text,
                LinkedinUrl = txtLinkedin.Text,
                InstagramUrl = txtInstagram.Text,
                TryHackMeUrl = txtTryHackMe.Text,
                YeteneklerMetni = txtYetenekler.Text,
                DeneyimlerMetni = txtDeneyimler.Text
            };

            Bildir(_servis.Guncelle(dto));
        }
    }
}
