using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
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
        // AYNI arka plan kodu Default.aspx ve ayrı bölüm sayfaları (Hakkimda.aspx, Projeler.aspx ...) için kullanılır.
        // Bir sayfada olmayan kontrolün alanı null kalır; Yaz/Bagla yardımcıları null olanı atlar.
        // Böylece her sayfa sadece kendi bölümünü gösterir, kod tekrar yazılmaz.
        protected string SayfaAdi { get { return Path.GetFileName(Request.Path); } }

        private static void Yaz(System.Web.UI.WebControls.Literal ltl, string metin)
        {
            if (ltl != null) ltl.Text = metin;
        }

        private static void Bagla(System.Web.UI.WebControls.Repeater rpt, object veri)
        {
            if (rpt == null) return;
            rpt.DataSource = veri;
            rpt.DataBind();
        }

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
            if (!IsPostBack && pnlSonuc != null && Request.QueryString["mesaj"] == "gonderildi")
                SonucGoster(true, Mesajlar.MesajGonderildi, null);
        }

        private void VerileriYukle()
        {
            // Bir bölüm yüklenemezse diğerleri yine gösterilir; hatalar tek kutuda toplanır.
            List<string> hatalar = new List<string>();

            HakkimdaYukle(hatalar);

            // Ayrı sayfalarda (Projeler.aspx vb.) sadece o sayfadaki bölümün verisi çekilir.
            if (rptProjeler != null || ltlProjeSayisi != null)
                ProjeleriYukle(hatalar);

            // INTERFACE NEW'LENEMEZ, ama interface TİPİNDE bir değişkene somut sınıfın nesnesi konabilir:
            //   IGaleriService servis = new GaleriManager();
            // using: Blok bitince servis.Dispose() otomatik çağrılır -> veritabanı bağlantısı kapanır.
            if (rptGaleri != null)
            using (IGaleriService galeriServisi = new GaleriManager())
            {
                IslemSonucu<List<GaleriDTO>> galeri = galeriServisi.GetirTumu(true);
                if (galeri.Basarili)
                {
                    Bagla(rptGaleri, galeri.Veri);
                }
                else hatalar.Add("Galeri: " + galeri.Mesaj);
            }

            if (pnlYuklemeHatasi != null) pnlYuklemeHatasi.Visible = hatalar.Count > 0;
            Yaz(ltlYuklemeHatasi, string.Join(" | ", hatalar));
        }

        private void ProjeleriYukle(List<string> hatalar)
        {
            using (IKategoriService kategoriServisi = new KategoriManager())
            {
                IslemSonucu<List<KategoriDTO>> kategoriler = kategoriServisi.GetirTumu(true);
                if (kategoriler.Basarili)
                {
                    // Sadece içinde proje olan kategoriler buton olarak gösterilir.
                    Bagla(rptKategoriler, kategoriler.Veri.Where(k => k.ProjeSayisi > 0).ToList());

                    // Kimlik kartındaki "PROJE" sayısı: Kategorilerdeki proje sayılarının toplamı.
                    Yaz(ltlProjeSayisi, kategoriler.Veri.Sum(k => k.ProjeSayisi).ToString());
                }
                else hatalar.Add("Kategoriler: " + kategoriler.Mesaj);
            }

            if (rptProjeler != null)
            using (IProjeService projeServisi = new ProjeManager())
            {
                // Kategori seçildiyse KATEGORİ ID'sine göre, seçilmediyse tüm projeler.
                IslemSonucu<List<ProjeDTO>> projeler = SeciliKategoriId.HasValue
                    ? projeServisi.GetirKategoriyeGore(SeciliKategoriId.Value, true)
                    : projeServisi.GetirTumu(true);

                if (projeler.Basarili)
                {
                    Bagla(rptProjeler, projeler.Veri);
                }
                else hatalar.Add("Projeler: " + projeler.Mesaj);
            }
        }

        // Hero'daki daktilo efektinin ilk satırı (veritabanındaki unvan).
        protected string UnvanMetni { get; private set; }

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

            // "İremnaz Kılıçer" -> 1. satır "İremnaz", 2. satır (renkli) "Kılıçer"
            string ad = (h.AdSoyad ?? "").Trim();
            int bosluk = ad.LastIndexOf(' ');
            Yaz(ltlAd, bosluk > 0 ? ad.Substring(0, bosluk) : ad);
            Yaz(ltlSoyad, bosluk > 0 ? ad.Substring(bosluk + 1) : "");

            UnvanMetni = h.Unvan;
            Yaz(ltlKisaBio, h.KisaBio);
            Yaz(ltlDetay, HakkimdaHtml(h.Detay));

            Yaz(ltlAdSoyad, h.AdSoyad);
            Yaz(ltlOkul, h.Okul);
            Yaz(ltlBolum, string.IsNullOrWhiteSpace(h.Sinif) ? h.Bolum : h.Bolum + " · " + h.Sinif);
            Yaz(ltlUnvan, h.Unvan);
            Yaz(ltlSehir, h.Sehir);
            Yaz(ltlEmail, h.Email);
            Yaz(ltlGno, h.Gno.HasValue ? h.Gno.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "-");

            // Yetenek ve deneyim listeleri de Hakkımda servisinden (DTO'daki hazır listeler).
            Bagla(rptYetenekGruplari, h.YetenekGruplari);
            Bagla(rptDeneyimler, h.DeneyimListesi);

            // İletişim kartları: Boş olan link listeye eklenmez.
            var baglantilar = new[]
            {
                new { Ikon = "in", Etiket = "LinkedIn",  Adres = h.LinkedinUrl,  Gorunen = KisaAdres(h.LinkedinUrl) },
                new { Ikon = "@",  Etiket = "E-posta",   Adres = "mailto:" + h.Email, Gorunen = h.Email },
                new { Ikon = "⌥",  Etiket = "GitHub",    Adres = h.GithubUrl,    Gorunen = KisaAdres(h.GithubUrl) },
                new { Ikon = "◎",  Etiket = "Instagram", Adres = h.InstagramUrl, Gorunen = KisaAdres(h.InstagramUrl) },
                new { Ikon = "⚑",  Etiket = "TryHackMe", Adres = h.TryHackMeUrl, Gorunen = KisaAdres(h.TryHackMeUrl) }
            };
            Bagla(rptBaglantilar, baglantilar.Where(b => !string.IsNullOrWhiteSpace(b.Gorunen)).ToList());

            // Fotoğraf dosyası sunucuda varsa göster; yoksa adın baş harflerini göster.
            bool fotoVar = !string.IsNullOrWhiteSpace(h.FotografYolu)
                           && File.Exists(Server.MapPath("~" + h.FotografYolu));
            if (pnlFoto != null) pnlFoto.Visible = fotoVar;
            Yaz(ltlBasHarfler, h.BasHarfler);
            if (fotoVar && imgProfil != null)
                imgProfil.ImageUrl = "~" + h.FotografYolu;
        }

        // ================= GÖRÜNÜM YARDIMCILARI (sadece HTML biçimlendirme, iş kuralı yok) =================

        private static readonly string[] YetenekIkonlari = { "🛡️", "🌐", "⌨️", "📡", "🤖", "🎨" };
        private static readonly string[] YetenekRenkleri = { "", "blue", "", "violet", "green", "violet" };

        protected string YetenekIkonu(int sira) { return YetenekIkonlari[sira % YetenekIkonlari.Length]; }
        protected string YetenekRengi(int sira) { return YetenekRenkleri[sira % YetenekRenkleri.Length]; }

        // Detay metni: Boş satırla ayrılan paragraflar. "⛨ " ile başlayan vurgulu kutu, "#" ile başlayan etiket listesi.
        // Her parça ÖNCE HtmlEncode edilir, sonra etiketlere sarılır (XSS önlemi).
        private static string HakkimdaHtml(string metin)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string ham in (metin ?? "").Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                string p = ham.Trim();
                if (p.StartsWith("⛨"))
                    sb.Append("<div class=\"about-highlight\"><span class=\"icon\">⛨</span><div>")
                      .Append(HttpUtility.HtmlEncode(p.Substring(1).Trim())).Append("</div></div>");
                else if (p.StartsWith("#"))
                {
                    sb.Append("<div class=\"about-tags\">");
                    foreach (string e in p.Substring(1).Split(','))
                        if (e.Trim().Length > 0)
                            sb.Append("<span class=\"about-tag\">").Append(HttpUtility.HtmlEncode(e.Trim())).Append("</span>");
                    sb.Append("</div>");
                }
                else
                    sb.Append("<p>").Append(HttpUtility.HtmlEncode(p)).Append("</p>");
            }
            return sb.ToString();
        }

        // Açıklamadaki paragrafları <p class="..."> olarak basar (encode edilerek).
        protected string ParagraflarHtml(object metin, string sinif)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string p in Convert.ToString(metin).Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries))
                sb.Append("<p class=\"").Append(sinif).Append("\">").Append(HttpUtility.HtmlEncode(p.Trim())).Append("</p>");
            return sb.ToString();
        }

        // Linki olan proje kartı tıklanabilir (yeni sekmede açılır).
        protected string LinkOzellikleri(object link)
        {
            string l = Convert.ToString(link);
            return string.IsNullOrWhiteSpace(l) ? ""
                : "href=\"" + HttpUtility.HtmlAttributeEncode(l) + "\" target=\"_blank\" rel=\"noopener\"";
        }

        protected string DurumHtml(object durum, bool linkVar)
        {
            string d = Convert.ToString(durum);
            if (d.IndexOf("Devam", StringComparison.OrdinalIgnoreCase) >= 0)
                return "<span>DEVAM EDİYOR</span>";
            return linkVar ? "<span class=\"arrow\">↗</span>" : "<span>" + HttpUtility.HtmlEncode(d.ToUpper(new System.Globalization.CultureInfo("tr-TR"))) + "</span>";
        }

        // Kartın altı: Rol yazılıysa rol, yoksa linkin kısa hali.
        protected string AltNot(object rol, object link)
        {
            string r = Convert.ToString(rol);
            return !string.IsNullOrWhiteSpace(r) ? r : KisaAdres(Convert.ToString(link));
        }

        private static readonly string[] GuvenlikKelimeleri = { "güvenli", "tls", "sertifika", "doğrulama", "saldırı", "log", "helmet", "yetki", "kayıt", "gizlilik" };
        private static readonly string[] YzKelimeleri = { "llm", "vlm", "yüz tanıma", "rag", "yapay" };
        private static readonly string[] XrKelimeleri = { "sanal", "3d", "blender", "unity" };

        // Etiketin rengi: güvenlik (kırmızımsı), yapay zeka (yeşil), XR (mor), diğerleri (cyan).
        protected string EtiketSinifi(object etiket)
        {
            string e = Convert.ToString(etiket).ToLowerInvariant();
            if (GuvenlikKelimeleri.Any(k => e.Contains(k))) return "sec";
            if (YzKelimeleri.Any(k => e.Contains(k))) return "ai";
            if (XrKelimeleri.Any(k => e.Contains(k))) return "xr";
            return "";
        }

        protected string TurSinifi(object tur)
        {
            string t = Convert.ToString(tur).ToLowerInvariant();
            if (t.Contains("gönüllü")) return "volunteer";
            if (t.Contains("topluluk") || t.Contains("görevli")) return "community";
            return "lab";
        }

        protected string BelgeUstBilgi(object tarih, object tur)
        {
            string t = Convert.ToString(tur);
            if (t.Equals("Platform", StringComparison.OrdinalIgnoreCase))
                return "Devam ediyor · " + t;
            return ((DateTime)tarih).ToString("dd.MM.yyyy") + " · " + t;
        }

        // "https://www.github.com/IMabes/" -> "github.com/IMabes"
        private static string KisaAdres(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            string k = url.Replace("https://", "").Replace("http://", "").Replace("www.", "");
            return k.TrimEnd('/');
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
            Response.Redirect("~/" + SayfaAdi + "?mesaj=gonderildi#iletisim", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void SonucGoster(bool basarili, string mesaj, List<string> hatalar)
        {
            pnlSonuc.Visible = true;
            pnlSonuc.CssClass = basarili ? "uyari uyari-basari" : "uyari uyari-hata";
            Yaz(ltlSonucMesaj, mesaj);
            Bagla(rptHatalar, hatalar ?? new List<string>());
        }
    }
}
