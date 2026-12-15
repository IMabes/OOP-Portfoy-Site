using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class Kategoriler : AdminSayfaTabani
    {
        private readonly IKategoriService _servis = new KategoriManager();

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
            IslemSonucu<List<KategoriDTO>> sonuc = _servis.GetirTumu(false);
            if (!sonuc.Basarili) { Bildir(sonuc); return; }
            rptKategoriler.DataSource = sonuc.Veri;
            rptKategoriler.DataBind();
        }

        protected void rptKategoriler_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = SayiOku(e.CommandArgument.ToString());

            if (e.CommandName == "Duzenle")
            {
                IslemSonucu<KategoriDTO> sonuc = _servis.GetirById(id);
                if (!sonuc.Basarili) { Bildir(sonuc); return; }

                hfId.Value = sonuc.Veri.Id.ToString();
                txtAd.Text = sonuc.Veri.Ad;
                txtAciklama.Text = sonuc.Veri.Aciklama;
                txtSiraNo.Text = sonuc.Veri.SiraNo.ToString();
                chkAktif.Checked = sonuc.Veri.AktifMi;
                ltlFormBaslik.Text = "Kategoriyi Düzenle";
            }
            else if (e.CommandName == "Sil")
            {
                // İçinde proje varsa Business "silinemez" mesajı döner.
                Bildir(_servis.Sil(id));
                if (hfId.Value == id.ToString())
                    FormuTemizle();
                ListeyiYukle();
            }
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            KategoriDTO dto = new KategoriDTO
            {
                Id = SayiOku(hfId.Value),
                Ad = txtAd.Text,
                Aciklama = txtAciklama.Text,
                SiraNo = SayiOku(txtSiraNo.Text),
                AktifMi = chkAktif.Checked
            };

            IslemSonucu sonuc = dto.Id == 0 ? _servis.Ekle(dto) : _servis.Guncelle(dto);
            Bildir(sonuc);

            if (sonuc.Basarili)
            {
                FormuTemizle();
                ListeyiYukle();
            }
        }

        protected void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            hfId.Value = "0";
            txtAd.Text = "";
            txtAciklama.Text = "";
            txtSiraNo.Text = "0";
            chkAktif.Checked = true;
            ltlFormBaslik.Text = "Yeni Kategori";
        }
    }
}
