using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI.Admin
{
    public partial class Projeler : AdminSayfaTabani
    {
        // INTERFACE TİPİNDE ALAN, SOMUT SINIF NESNESİ:
        //   "new IProjeService()" yazılamaz -> interface'in gövdesi (kodu) yoktur, ondan nesne üretilemez.
        //   "new ProjeManager()" yazılır ve interface tipindeki değişkene konur.
        // Sayfa sadece IProjeService'in metotlarını görür; arkadaki sınıf değişse bu sayfa değişmez.
        private readonly IProjeService _projeServisi = new ProjeManager();
        private readonly IKategoriService _kategoriServisi = new KategoriManager();

        // Sayfa bitince servisleri kapat (Dispose -> Dal -> DbContext).
        protected override void OnUnload(EventArgs e)
        {
            _projeServisi.Dispose();
            _kategoriServisi.Dispose();
            base.OnUnload(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Liste ve dropdown'lar sadece ilk açılışta yüklenir; postback'te ViewState'ten gelir.
            if (!IsPostBack)
            {
                KategorileriYukle();
                ListeyiYukle();
            }
        }

        private void ListeyiYukle()
        {
            int kategoriId = SayiOku(ddlFiltre.SelectedValue);

            // Kategori seçildiyse KATEGORİ ID'sine göre (GetirKategoriyeGore), seçilmediyse hepsi.
            IslemSonucu<List<ProjeDTO>> sonuc = kategoriId > 0
                ? _projeServisi.GetirKategoriyeGore(kategoriId, false)
                : _projeServisi.GetirTumu(false);

            if (!sonuc.Basarili)
            {
                Bildir(sonuc);
                return;
            }
            rptProjeler.DataSource = sonuc.Veri;
            rptProjeler.DataBind();
        }

        private void KategorileriYukle()
        {
            IslemSonucu<List<KategoriDTO>> sonuc = _kategoriServisi.GetirTumu(false);
            if (!sonuc.Basarili)
            {
                Bildir(sonuc);
                return;
            }

            // DataTextField: Görünen metin, DataValueField: Arka planda tutulan değer (Id).
            ddlKategori.DataSource = sonuc.Veri;
            ddlKategori.DataTextField = "Ad";
            ddlKategori.DataValueField = "Id";
            ddlKategori.DataBind();
            ddlKategori.Items.Insert(0, new ListItem("-- Seçin --", "0"));

            ddlFiltre.DataSource = sonuc.Veri;
            ddlFiltre.DataTextField = "Ad";
            ddlFiltre.DataValueField = "Id";
            ddlFiltre.DataBind();
            ddlFiltre.Items.Insert(0, new ListItem("Tümü", "0"));
        }

        protected void ddlFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListeyiYukle();
        }

        protected void rptProjeler_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = SayiOku(e.CommandArgument.ToString());

            if (e.CommandName == "Duzenle")
            {
                IslemSonucu<ProjeDTO> sonuc = _projeServisi.GetirById(id);
                if (!sonuc.Basarili)
                {
                    Bildir(sonuc);
                    return;
                }
                FormuDoldur(sonuc.Veri);
            }
            else if (e.CommandName == "Sil")
            {
                Bildir(_projeServisi.Sil(id));
                if (hfId.Value == id.ToString())
                    FormuTemizle();
                ListeyiYukle();
            }
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            // Formdan DTO oluşturulur. Doğrulama burada DEĞİL, Business'ta (FluentValidation).
            ProjeDTO dto = new ProjeDTO
            {
                Id = SayiOku(hfId.Value),
                Baslik = txtBaslik.Text,
                KategoriId = SayiOku(ddlKategori.SelectedValue),
                Aciklama = txtAciklama.Text,
                Teknolojiler = txtTeknolojiler.Text,
                Rol = txtRol.Text,
                Durum = ddlDurum.SelectedValue,
                Link = txtLink.Text,
                SiraNo = SayiOku(txtSiraNo.Text),
                AktifMi = chkAktif.Checked
            };

            // Id 0 ise yeni kayıt (CREATE), değilse güncelleme (UPDATE).
            IslemSonucu sonuc = dto.Id == 0 ? _projeServisi.Ekle(dto) : _projeServisi.Guncelle(dto);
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

        private void FormuDoldur(ProjeDTO p)
        {
            hfId.Value = p.Id.ToString();
            ltlFormBaslik.Text = "Projeyi Düzenle";
            txtBaslik.Text = p.Baslik;
            txtAciklama.Text = p.Aciklama;
            txtTeknolojiler.Text = p.Teknolojiler;
            txtRol.Text = p.Rol;
            txtLink.Text = p.Link;
            txtSiraNo.Text = p.SiraNo.ToString();
            chkAktif.Checked = p.AktifMi;
            SeciliYap(ddlKategori, p.KategoriId.ToString());
            SeciliYap(ddlDurum, p.Durum);
        }

        private void FormuTemizle()
        {
            hfId.Value = "0";
            ltlFormBaslik.Text = "Yeni Proje";
            txtBaslik.Text = "";
            txtAciklama.Text = "";
            txtTeknolojiler.Text = "";
            txtRol.Text = "";
            txtLink.Text = "";
            txtSiraNo.Text = "0";
            chkAktif.Checked = true;
            ddlKategori.SelectedIndex = 0;
            ddlDurum.SelectedIndex = 0;
        }
    }
}
