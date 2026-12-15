using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    /// <summary>
    /// Galeri yönetimi. Sınıf adı "GaleriSayfasi": "Galeri" adı DTO/Entity ile karışmasın diye.
    /// Dosya kaydetme kuralları (uzantı, boyut, güvenli dosya adı) bu sayfada DEĞİL, GaleriManager'da.
    /// </summary>
    public partial class GaleriSayfasi : AdminSayfaTabani
    {
        private readonly IGaleriService _servis = new GaleriManager();

        protected override void OnUnload(EventArgs e)
        {
            _servis.Dispose();
            base.OnUnload(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtTarih.Text = TarihYaz(DateTime.Today);
                ListeyiYukle();
            }
        }

        private void ListeyiYukle()
        {
            IslemSonucu<List<GaleriDTO>> sonuc = _servis.GetirTumu(false);
            if (!sonuc.Basarili) { Bildir(sonuc); return; }
            rptGaleri.DataSource = sonuc.Veri;
            rptGaleri.DataBind();
        }

        protected void rptGaleri_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = SayiOku(e.CommandArgument.ToString());

            if (e.CommandName == "Duzenle")
            {
                IslemSonucu<GaleriDTO> sonuc = _servis.GetirById(id);
                if (!sonuc.Basarili) { Bildir(sonuc); return; }

                GaleriDTO g = sonuc.Veri;
                hfId.Value = g.Id.ToString();
                hfGorselYolu.Value = g.GorselYolu;
                txtBaslik.Text = g.Baslik;
                txtAciklama.Text = g.Aciklama;
                txtTarih.Text = TarihYaz(g.Tarih);
                txtSiraNo.Text = g.SiraNo.ToString();
                chkAktif.Checked = g.AktifMi;
                SeciliYap(ddlTur, g.Tur);

                pnlMevcutGorsel.Visible = g.GorselVarMi;
                chkGorselKaldir.Checked = false;
                if (g.GorselVarMi)
                    imgMevcut.ImageUrl = "~" + g.GorselYolu;

                ltlFormBaslik.Text = "Kaydı Düzenle";
            }
            else if (e.CommandName == "Sil")
            {
                Bildir(_servis.Sil(id));
                if (hfId.Value == id.ToString())
                    FormuTemizle();
                ListeyiYukle();
            }
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string gorselYolu = chkGorselKaldir.Checked ? null : hfGorselYolu.Value;

            // Yeni dosya seçildiyse önce Business'a kaydettiriyoruz (kontroller orada).
            if (fuGorsel.HasFile)
            {
                IslemSonucu<string> yukleme = _servis.GorselKaydet(
                    fuGorsel.PostedFile.InputStream,
                    fuGorsel.FileName,
                    fuGorsel.PostedFile.ContentLength,
                    Server.MapPath("~/Content/galeri"));

                if (!yukleme.Basarili)
                {
                    Bildir(yukleme);
                    return;
                }
                gorselYolu = yukleme.Veri;
            }

            GaleriDTO dto = new GaleriDTO
            {
                Id = SayiOku(hfId.Value),
                Baslik = txtBaslik.Text,
                Aciklama = txtAciklama.Text,
                Tur = ddlTur.SelectedValue,
                Tarih = TarihOku(txtTarih.Text) ?? DateTime.MinValue,
                GorselYolu = gorselYolu,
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
            hfGorselYolu.Value = "";
            txtBaslik.Text = "";
            txtAciklama.Text = "";
            txtTarih.Text = TarihYaz(DateTime.Today);
            txtSiraNo.Text = "0";
            chkAktif.Checked = true;
            chkGorselKaldir.Checked = false;
            pnlMevcutGorsel.Visible = false;
            ddlTur.SelectedIndex = 0;
            ltlFormBaslik.Text = "Yeni Galeri Kaydı";
        }
    }
}
