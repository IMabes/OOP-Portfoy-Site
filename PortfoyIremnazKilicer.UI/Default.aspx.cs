using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Concrete;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.UI
{
    /// <summary>
    /// Ana sayfa. Bu sınıfta iş kuralı veya veritabanı kodu YOK.
    /// Sayfadaki her veri İŞ KATMANINDAN (Business) gelir: Servisten veri iste -> kontrollere bağla.
    /// UI projesi DataProvider'ı ve Entity'yi referans bile almaz.
    /// </summary>
    public partial class Default : Page
    {
        // Adres çubuğundaki ?kategori=3 değeri. Yoksa null (= tüm projeler).
        protected int? SeciliKategoriId { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            int kategoriId;
            if (int.TryParse(Request.QueryString["kategori"], out kategoriId))
                SeciliKategoriId = kategoriId;

            // Repeater'larda ViewState kapalı olduğu için veriyi her istekte (postback dahil) yüklüyoruz.
            VerileriYukle();

            // Post/Redirect/Get: Mesaj gönderilince sayfa "?mesaj=gonderildi" ile yeniden açılır.
            if (!IsPostBack && Request.QueryString["mesaj"] == "gonderildi")
                SonucGoster(true, Mesajlar.MesajGonderildi, null);
        }

        private void VerileriYukle()
        {
            // Bir bölüm yüklenemezse diğerleri yine gösterilir; hatalar tek kutuda toplanır.
            List<string> hatalar = new List<string>();

            HakkimdaYukle(hatalar);
            ProjeleriYukle(hatalar);

            // INTERFACE NEW'LENEMEZ, ama interface TİPİNDE bir değişkene somut sınıfın nesnesi konabilir:
            //   IGaleriService servis = new GaleriManager();
            // using: Blok bitince servis.Dispose() otomatik çağrılır -> veritabanı bağlantısı kapanır.
            using (IGaleriService galeriServisi = new GaleriManager())
            {
                IslemSonucu<List<GaleriDTO>> galeri = galeriServisi.GetirTumu(true);
                if (galeri.Basarili)
                {
                    rptGaleri.DataSource = galeri.Veri;
                    rptGaleri.DataBind();
                }
                else hatalar.Add("Galeri: " + galeri.Mesaj);
            }

            pnlYuklemeHatasi.Visible = hatalar.Count > 0;
            ltlYuklemeHatasi.Text = string.Join(" | ", hatalar);
        }

        private void ProjeleriYukle(List<string> hatalar)
        {
            using (IKategoriService kategoriServisi = new KategoriManager())
            {
                IslemSonucu<List<KategoriDTO>> kategoriler = kategoriServisi.GetirTumu(true);
                if (kategoriler.Basarili)
                {
                    // Sadece içinde proje olan kategoriler buton olarak gösterilir.
                    rptKategoriler.DataSource = kategoriler.Veri.Where(k => k.ProjeSayisi > 0).ToList();
                    rptKategoriler.DataBind();
                }
                else hatalar.Add("Kategoriler: " + kategoriler.Mesaj);
            }

            using (IProjeService projeServisi = new ProjeManager())
            {
                // Kategori seçildiyse KATEGORİ ID'sine göre, seçilmediyse tüm projeler.
                IslemSonucu<List<ProjeDTO>> projeler = SeciliKategoriId.HasValue
                    ? projeServisi.GetirKategoriyeGore(SeciliKategoriId.Value, true)
                    : projeServisi.GetirTumu(true);

                if (projeler.Basarili)
                {
                    rptProjeler.DataSource = projeler.Veri;
                    rptProjeler.DataBind();
                }
                else hatalar.Add("Projeler: " + projeler.Mesaj);
            }
        }

        private void HakkimdaYukle(List<string> hatalar)
        {
            IslemSonucu<HakkimdaDTO> sonuc;
            using (IHakkimdaService servis = new HakkimdaManager())
            {
                sonuc = servis.Getir();
            }

            if (!sonuc.Basarili)
            {
                hatalar.Add("Hakkımda: " + sonuc.Mesaj);
                return;
            }

            HakkimdaDTO h = sonuc.Veri;
            ltlAdSoyad.Text = h.AdSoyad;
            ltlUnvan.Text = h.Unvan;
            ltlKisaBio.Text = h.KisaBio;

            // Detay metnini önce encode ediyoruz (XSS), SONRA satır sonlarını <br /> yapıyoruz.
            ltlDetay.Text = HttpUtility.HtmlEncode(h.Detay ?? "").Replace("\n", "<br />");

            ltlOkul.Text = h.Okul;
            ltlBolum.Text = h.Bolum;
            ltlSinif.Text = h.Sinif;
            ltlGno.Text = h.Gno.HasValue ? h.Gno.Value.ToString("0.00") : "-";
            ltlSehir.Text = h.Sehir;

            hlEmail.Text = h.Email;
            hlEmail.NavigateUrl = "mailto:" + h.Email;

            // Yetenek ve deneyim listeleri de Hakkımda servisinden (DTO'daki hazır listeler).
            rptYetenekGruplari.DataSource = h.YetenekGruplari;
            rptYetenekGruplari.DataBind();
            rptDeneyimler.DataSource = h.DeneyimListesi;
            rptDeneyimler.DataBind();

            // Fotoğraf dosyası sunucuda varsa göster; yoksa adın baş harflerini göster.
            bool fotoVar = !string.IsNullOrWhiteSpace(h.FotografYolu)
                           && File.Exists(Server.MapPath("~" + h.FotografYolu));
            imgProfil.Visible = fotoVar;
            pnlBasHarf.Visible = !fotoVar;
            if (fotoVar)
                imgProfil.ImageUrl = "~" + h.FotografYolu;
            else
                ltlBasHarfler.Text = h.BasHarfler;
        }

        protected void btnGonder_Click(object sender, EventArgs e)
        {
            // Bal küpü doluysa: Bot. Kaydetmeden "gönderildi" diyoruz ki bot fark etmesin.
            if (!string.IsNullOrEmpty(txtWebsite.Text))
            {
                BasariylaYonlendir();
                return;
            }

            IletisimMesajiDTO dto = new IletisimMesajiDTO
            {
                AdSoyad = txtAdSoyad.Text,
                Email = txtEmail.Text,
                Konu = txtKonu.Text,
                Mesaj = txtMesaj.Text
            };

            // Validation + kayıt + hata yönetimi Business'ta. UI sadece sonucu gösterir.
            IslemSonucu sonuc;
            using (IIletisimService servis = new IletisimManager())
            {
                sonuc = servis.Gonder(dto);
            }

            if (sonuc.Basarili)
                BasariylaYonlendir();
            else
                SonucGoster(false, sonuc.Mesaj, sonuc.Hatalar);
        }

        /// <summary>
        /// Post/Redirect/Get: Başarılı POST'tan sonra sayfayı GET ile yeniden açarız;
        /// F5'e basılınca form tekrar gönderilmez (aynı mesaj iki kez kaydedilmez).
        /// </summary>
        private void BasariylaYonlendir()
        {
            Response.Redirect("~/Default.aspx?mesaj=gonderildi#iletisim", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void SonucGoster(bool basarili, string mesaj, List<string> hatalar)
        {
            pnlSonuc.Visible = true;
            pnlSonuc.CssClass = basarili ? "uyari uyari-basari" : "uyari uyari-hata";
            ltlSonucMesaj.Text = mesaj;
            rptHatalar.DataSource = hatalar ?? new List<string>();
            rptHatalar.DataBind();
        }
    }
}
