using System;
using System.Collections.Generic;
using System.Data.Entity;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Context
{
    /// <summary>
    /// Veritabanı başlatıcı (MIGRATION YERİNE).
    /// CreateDatabaseIfNotExists: Uygulama SQL Server'a ilk bağlandığında veritabanı YOKSA
    /// tabloları oluşturur ve Seed'i çalıştırır. Veritabanı varsa hiçbir şeye dokunmaz.
    /// İçerik https://www.iremnazkilicer.com adresinden alınmıştır.
    /// </summary>
    public class PortfoyInitializer : CreateDatabaseIfNotExists<PortfoyContext>
    {
        protected override void Seed(PortfoyContext context)
        {
            HakkimdaEkle(context);
            KategoriVeProjeleriEkle(context);
            GaleriEkle(context);
            AdminEkle(context);

            context.SaveChanges();
            base.Seed(context);
        }

        private void HakkimdaEkle(PortfoyContext context)
        {
            context.Hakkimda.Add(new Hakkimda
            {
                AdSoyad = "İremnaz Kılıçer",
                Unvan = "XRLab Siber Güvenlik Ekibi Üyesi",
                KisaBio = "Siber güvenlik odaklı bir geliştiriciyim ve MCBÜ XRLab Siber Güvenlik Ekibi'nde yer alıyorum. "
                        + "CTF, OSINT ve log analizi üzerine çalışıyor; IoT ve yapay zekâ ile geliştirdiğim sistemlerin güvenliğini "
                        + "temelden sağlamayı, bağlı cihaz ekosistemlerini anlamayı ve yapay zekâ modellerini gerçek dünya problemlerine "
                        + "uygulamayı hedefliyorum. Her gün daha fazlasını öğrenmek ve geleceğin teknolojilerini inşa etmek benim için en büyük motivasyon.",

                // Paragraflar boş satırla ayrılır. "⛨ " ile başlayan paragraf vurgulu kutu,
                // "#" ile başlayan satır etiket listesi olarak gösterilir (UI biçimlendirir).
                Detay = string.Join("\n\n", new[]
                {
                    "Manisa Celal Bayar Üniversitesi Bilgisayar Programcılığı 2. sınıf öğrencisiyim. Odak alanım siber güvenlik ve ağ güvenliği: ağ temelleri, Linux, log analizi ve SOC alarm analizi üzerine çalışıyor; CTF ve OSINT ile pratik yapıyor, Python ile güvenlik araçları yazıyorum.",
                    "MCBÜ XRLab'de siber güvenlik ekibinde yer alıyorum. Dönem projemiz ARİA'da ağ ve cihaz güvenliğinden sorumluyum: verinin MQTT üzerinden TLS ile şifreli ve yalnızca yetkili cihazlar arasında taşınması, cihaz sertifikaları ve onaylanan aksiyonların kayıt altına alınması benim alanımda.",
                    "⛨ Bir sistemin güvenliğinin, verinin ağda nasıl taşındığıyla başladığına inanıyorum. Trafiği ve logları okumayı, şüpheli davranışı erken yakalamayı ve güvenliği sonradan eklenen bir özellik değil, ağın ilk katmanı olarak kurmayı hedefliyorum.",
                    "TryHackMe'de global ilk %8'deyim (52 oda, 11 rozet); Hack The Box'ta seviye 5'teyim ve Hack The Boo 2025 CTF'ine katıldım. Türkiye Siber Vatan Programı 2026 dönemi CTF seçme sınavında 6350 puanla İzmir'de 57. oldum; şu anda Siber Vatan 2027 programında Manisa'dan aday öğrenciyim.",
                    "Cassandra Siber Güvenlik Topluluğu'nda üye olarak başlayıp kurucu ortak olarak devam ettim. Şu anda siber güvenlik alanında staj fırsatı arıyorum.",
                    "#CTF, OSINT, Log Analizi, SOC Alarm Analizi, Ağ Temelleri, Ağ Güvenliği, MQTT / TLS, Linux, Python"
                }),
                Okul = "Manisa Celal Bayar Üniversitesi",
                Bolum = "Bilgisayar Programcılığı (Önlisans)",
                Sinif = "2. Sınıf",
                Gno = 3.45m,
                Sehir = "İzmir, Türkiye",
                Email = "iremnazkilicer.dev@gmail.com",
                FotografYolu = "/Content/img/profil.png",

                // Her satır bir yetenek grubu: "Başlık: etiket, etiket, ..."
                Yetenekler = string.Join("\n", new[]
                {
                    "Siber Güvenlik: CTF, OSINT, Log Analizi, SOC Alarm Analizi, Saldırı Tespiti (IDS), Web Güvenliği, Adli Bilişim Temelleri, İki Faktörlü Doğrulama, API Anahtarı & Rate Limiting",
                    "Ağ & Sistem: Ağ Temelleri, TCP/IP, HTTP & Web İstekleri, Kablolama & Fiber Optik, Linux, Docker, MQTT / TLS, Cihaz Sertifikaları, Git",
                    "Programlama & Web: Python, C++, C#, JavaScript, PHP, Solidity, Node.js, FastAPI, Flask, .NET · WinForms, HTML, CSS, SQL, MySQL, SQLite",
                    "IoT & Gömülü Sistemler: ESP32, ESP32-CAM, RFID (MFRC522), Sensör Entegrasyonu, OTA Güncelleme, FreeRTOS",
                    "Yapay Zekâ: LLM / VLM Entegrasyonu, Yerel LLM (Ollama), RAG, Yüz Tanıma (DeepFace), Bilgisayarlı Görü",
                    "3D Tasarım & XR: Blender, Unity, 3D Heykel Modelleme"
                }),

                // Her satır bir deneyim: "Tarih | Pozisyon | Kurum | Tür | Açıklama" (son ikisi isteğe bağlı)
                Deneyimler = string.Join("\n", new[]
                {
                    "2026 Kasım — Devam ediyor | Aday Öğrenci | Türkiye Siber Vatan Programı 2027 · Manisa (Zafer Kalkınma Ajansı) | Siber Güvenlik Eğitim Programı | 18.10.2026'daki başvurum kabul edildi ve 05.11.2026'da programa Manisa'dan aday öğrenci olarak kaydoldum. Siber Vatan Koordinatörlüğü'nün yürüttüğü 2027 Programı Atölye Eğitimi'ne (çevrim içi, 12.11.2026 – 31.01.2027) devam ediyorum.",
                    "2025 Ekim — Devam ediyor | Siber Güvenlik Ekibi Üyesi | Manisa CBÜ — XRLab (Genişletilmiş Gerçeklik Laboratuvarı) | Araştırma Laboratuvarı | XRLab'in siber güvenlik ekibinde CTF, OSINT, log analizi ve SOC alarm analizi üzerine çalışıyorum. ARİA fabrika asistanı projesinde IoT ve güvenlik katmanından sorumluyum; Community Talks atölyelerinde kolaylaştırıcı ve katılımcı olarak yer alıyorum.",
                    "2026 Temmuz — Devam ediyor | 3D Artist | AIGAI VR · MCBÜ XRLab & Aigai Kazı Başkanlığı | ESC30 Hibeli Proje | Aigai Antik Kenti'ni Unity ve Blender ile sanal gerçeklikte canlandıran projede heykel modellemesi yapıyorum. 2,70 m'lik Hestia heykelini ve 6 hayırsever onurlandırma heykelini modelledim.",
                    "2026 | Stant Görevlisi | 95. İzmir Enternasyonel Fuarı · XRLab adına | Görevli | Sürdürülebilirlik ve Kent Stratejileri Şube Müdürlüğü standında XRLab adına görev aldım.",
                    "21 Nisan 2026 | Atölye Kolaylaştırıcısı | XRLab Community Talks — Etik Hackerlik: Adli Bilişim ve Siber Güvenlik | Topluluk | Siber güvenliğin ve adli bilişimin temelleri ile kişisel siber güvenlik konularını kapsayan atölyede kolaylaştırıcı olarak görev aldım.",
                    "16 Nisan 2026 | Gönüllü — XRLab Deneyim Alanı | İnci Vakfı · Hem İşte Hem Eğitimde #BirlikteMümkün | Gönüllülük | #BirlikteMümkün etkinliğinde XRLab Deneyim Alanı'nda gönüllü olarak görev aldım.",
                    "2026 — Devam ediyor | IoT & Yapay Zeka Araştırmacısı | Bağımsız Araştırma & Geliştirme | Kişisel Ar-Ge | Nesnelerin İnterneti ve yapay zekâ kesişiminde bağlı sistemlerin güvenliği üzerine kişisel projeler geliştiriyorum: SecureRoom AI, mini IDS ve yerel LLM sohbet asistanı bunlardan bazıları."
                }),

                GithubUrl = "https://github.com/IMabes",
                LinkedinUrl = "https://linkedin.com/in/iremnaz-kilicer",
                InstagramUrl = "https://www.instagram.com/irembytes/",
                TryHackMeUrl = "https://tryhackme.com/p/iremnazkilicer"
            });
        }

        private void KategoriVeProjeleriEkle(PortfoyContext context)
        {
            Kategori iot = new Kategori { Ad = "IoT ve Donanım", SiraNo = 1 };
            Kategori guvenlik = new Kategori { Ad = "Siber Güvenlik", SiraNo = 2 };
            Kategori yz = new Kategori { Ad = "Yapay Zeka", SiraNo = 3 };
            Kategori yazilim = new Kategori { Ad = "Web ve Masaüstü", SiraNo = 4 };
            Kategori xr = new Kategori { Ad = "3D ve XR", SiraNo = 5 };
            Kategori blockchain = new Kategori { Ad = "Blockchain", SiraNo = 6 };

            // Projeyi eklerken Kategori nesnesini veriyoruz; EF hem kategoriyi ekler
            // hem de KategoriId foreign key'ini kendisi doldurur. Rol: kartın altındaki not.
            context.Projeler.AddRange(new List<Proje>
            {
                new Proje { SiraNo = 1, Kategori = iot, Baslik = "ARİA — Türkçe Konuşan Fabrika Asistanı",
                    Aciklama = "Üretim müdürünün \"Bu hafta Hat 2'de verim neden düştü?\" gibi bir soruyu Türkçe sorup grafik ve görsel kanıtla cevap alabildiği fabrika asistanı. Titreşim, kamera, enerji ve güvenlik verisi tek bir zaman serisi veritabanında toplanır; gerekirse kamera görüntüsü bir görüntü modeline (VLM) inceletilir. Riskli durumda aksiyon önerir ama insan onayı olmadan hiçbir makineyi çalıştırmaz.\n\nRolüm: IoT ve siber güvenlik — ESP32 sensör yazılımı, MQTT üzerinden TLS ile şifreli ve yalnızca yetkili cihazlar arası veri taşıma, cihaz sertifikaları ve onaylanan aksiyonların denetim kaydı.",
                    Teknolojiler = "MQTT/TLS, Cihaz Sertifikaları, ESP32, FastAPI, TimescaleDB, Docker, LLM · VLM", Rol = "Dönem projesi · 3 kişilik ekip", Durum = "Devam ediyor" },
                new Proje { SiraNo = 2, Kategori = iot, Baslik = "SecureRoom AI — RFID ve Yüz Doğrulamalı Geçiş Kontrolü",
                    Aciklama = "ESP32 ve MFRC522 ile okunan kart UID'si Wi-Fi üzerinden Flask API'ye gönderilir; ESP32-CAM ile çekilen fotoğraf kayıtlı yüzle (DeepFace · ArcFace) karşılaştırılır. Kart doğru olsa bile yüz uyuşmazsa giriş \"şüpheli\" olarak reddedilir. Tüm denemeler SQLite'a loglanır, kartlar ve kayıtlar web tabanlı yönetim panelinden yönetilir.",
                    Teknolojiler = "IoT Güvenliği, 2 Faktörlü Doğrulama, ESP32, Flask, SQLite, Yüz Tanıma", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/rfid-personel-takip-sistemi" },
                new Proje { SiraNo = 3, Kategori = guvenlik, Baslik = "Web Log Analyzer & Mini IDS",
                    Aciklama = "Apache/Nginx access loglarını satır satır ayrıştırıp SQL Injection, XSS, Directory Traversal ve Brute Force saldırılarını tespit eden komut satırı aracı. İmza tabanlı tespit ve kayan pencere yöntemi kullanır; sonuçları terminale ve zaman damgalı JSON rapora yazar. Yalnızca Python standart kütüphanesiyle yazıldı.",
                    Teknolojiler = "Saldırı Tespiti, Log Analizi, Python, JSON Raporlama", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Web-Log-Analyzer---Mini-IDS" },
                new Proje { SiraNo = 4, Kategori = guvenlik, Baslik = "Hoacking — Siber Güvenlik Eğitim Platformu",
                    Aciklama = "Kullanıcıların siber güvenlik bilgisini konu bazlı testlerle ölçtüğü web platformu. Kayıt/giriş, kurs ve modül sayfaları, quiz sistemi, blog, profil ve yönetici paneli içerir. API, güvenlik başlıkları (Helmet) ve istek sınırlama (rate limiting) ile korunur.",
                    Teknolojiler = "Web Güvenliği, Node.js · Express, MySQL, Helmet · Rate Limit", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Hoacking" },
                new Proje { SiraNo = 5, Kategori = yazilim, Baslik = "PotLife — Boyahane Karışım ve Pot Ömrü Takibi",
                    Aciklama = "Boyahanelerde kâğıt kalemle ya da hatalı Excel tablolarıyla tutulan iki bileşenli boya/vernik karışım kayıtlarını dijitale taşıyan masaüstü uygulaması. Reçete ve bileşen oranlarını tanımlar, tartımda tolerans dışı sapmaları yakalar, her karışımın kalan pot ömrünü hesaplar; tüketim ve imha miktarlarını raporlayıp grafiğe döker. Kayıtlar silinmez, hatalar ters kayıtla düzeltilir; kullanıcılar rollerine göre yetkilendirilir.",
                    Teknolojiler = "C#, .NET Framework 4.8, Windows Forms, SQLite, Rol Tabanlı Yetki, Değiştirilemez Kayıt", Rol = "Ders projesi · DataWitches ekibi", Durum = "Devam ediyor" },
                new Proje { SiraNo = 6, Kategori = xr, Baslik = "Aigai VR — Antik Kenti Sanal Gerçeklikte Canlandırma",
                    Aciklama = "Aigai Antik Kenti'ni Unity ve Blender ile sanal gerçeklikte yeniden canlandıran projede heykel modellemesi yapıyorum. Meclis binasının (bouleuterion) Helenistik dönemden kalan 2,70 m'lik Hestia heykelini ve 6 hayırsever onurlandırma heykelini modelledim.",
                    Teknolojiler = "Sanal Gerçeklik, 3D Modelleme, Blender, Unity", Durum = "Devam ediyor",
                    Link = "https://www.instagram.com/aigaivrprojesi/" },
                new Proje { SiraNo = 7, Kategori = yz, Baslik = "Local AI Chat — Tamamen Yerel Sohbet Asistanı",
                    Aciklama = "Bulut API'si olmadan Ollama üzerinden yerel bir dil modeli çalıştıran Türkçe sohbet uygulaması. Yanıtlar akış (streaming) olarak gelir; geçmiş mesajlar embedding'e dönüştürülüp kosinüs benzerliğiyle geri çağrılır (mini-RAG). Veri cihazdan çıkmaz.",
                    Teknolojiler = "Yerel LLM, RAG, FastAPI, Ollama, Gizlilik", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Local-Ai-Chat" },
                new Proje { SiraNo = 8, Kategori = iot, Baslik = "ESP32 Cookbook",
                    Aciklama = "ESP32 modüllerini konu bazlı klasörlerde toplayan kod koleksiyonu: Wi-Fi bağlantısı, MQTT ile mesajlaşma, OTA (kablosuz) firmware güncelleme ve FreeRTOS ile çoklu görev örnekleri.",
                    Teknolojiler = "ESP32, C++, MQTT, OTA, FreeRTOS", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/esp32_cookbook" },
                new Proje { SiraNo = 9, Kategori = yz, Baslik = "Yapay Zekâ ve Bilgisayarlı Görü Çalışmaları",
                    Aciklama = "\"Projelerle Yapay Zekâ ve Bilgisayarlı Görü\" kitabındaki uygulamaları okunabilirliği ve performansı iyileştirerek yeniden yazdığım arşiv: Levenshtein, kosinüs ve renk benzerliği algoritmaları, doküman karşılaştırma ve bulanık mantıkla karar verme.",
                    Teknolojiler = "Python, Benzerlik Algoritmaları, Bulanık Mantık, NumPy", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/YapayZekaveBilgisayarliGoru" },
                new Proje { SiraNo = 10, Kategori = blockchain, Baslik = "Solidity Akıllı Kontrat Çalışmaları",
                    Aciklama = "Ethereum akıllı kontrat alıştırmaları ve mini projeler: ERC20 token ve cüzdanı, aşamalı ödeme akışlı escrow kontratları, freelance iş escrow'u ve harçlık bankası kontratı. OpenZeppelin kütüphanesi kullanıldı.",
                    Teknolojiler = "Solidity, Ethereum, ERC20, OpenZeppelin, Akıllı Kontrat", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Solidity-Learning" },
                new Proje { SiraNo = 11, Kategori = yazilim, Baslik = "Akıllı Üretim ve İş Takip Sistemi",
                    Aciklama = "KOBİ'ler için iş emri, sipariş, müşteri ve üretim takibi yapan web uygulaması. Kullanıcı yönetimi, raporlama, iş emri yazdırma ve bildirim modülleri içerir.",
                    Teknolojiler = "PHP, Veritabanı, Web Uygulaması, Raporlama", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/AkilliUretimVeIsTakipEmri" },
                new Proje { SiraNo = 12, Kategori = yazilim, Baslik = "MirrorStudio — Kurumsal Tanıtım Sitesi",
                    Aciklama = "2024'te geliştirdiğim çok sayfalı kurumsal web sitesi: ana sayfa, hakkımızda, projeler, çözüm ortakları ve iletişim sayfaları.",
                    Teknolojiler = "HTML, CSS, JavaScript", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/MirrorStudio" }
            });
        }

        private void GaleriEkle(PortfoyContext context)
        {
            // Belgeler (sertifika ve etkinlikler) galeri kaydı olarak tutulur. Tur: kartın üstündeki etiket.
            Func<string, string, string, DateTime, int, Galeri> belge = (baslik, tur, aciklama, tarih, sira) =>
                new Galeri { Tur = tur, Baslik = baslik, Aciklama = aciklama, Tarih = tarih, SiraNo = sira };

            context.Galeri.AddRange(new List<Galeri>
            {
                belge("Ağ Sistemlerinin Temelleri (Cat5, Fiber Optik ve Bağlantılı Sistemler)", "Atölye", "MCBÜ XRLab Community Talks 2026 · Katılım belgesi", new DateTime(2026, 10, 13), 1),
                belge("NoSQL Veritabanı Çözümleri", "Atölye", "MCBÜ XRLab Community Talks 2026 · Katılım belgesi", new DateTime(2026, 5, 5), 2),
                belge("OTGET Game Jam 3 — Takım Ekinoks", "Yarışma", "MCBÜ Oyun Tasarımı ve Geliştiricileri Topluluğu · XRLab ev sahipliğinde, ÜNİDES destekli. Oyunun dünya ve karakter çizimlerini yaptım.", new DateTime(2026, 4, 24), 3),
                belge("İnci Vakfı #BirlikteMümkün — Teşekkür Belgesi", "Gönüllülük", "Hem İşte Hem Eğitimde programı · XRLab Deneyim Alanı'nda gönüllü katkı", new DateTime(2026, 4, 16), 4),
                belge("Türkiye Siber Vatan Programı — CTF Seçme Sınavı", "CTF Sınavı", "2026 dönemi seçme sınavı · 6350 puan, İzmir'de 57.", new DateTime(2025, 12, 25), 5),
                belge("Hack The Boo 2025", "CTF", "Hack The Box CTF yarışması · Katılım sertifikası", new DateTime(2025, 10, 24), 6),
                belge("TryHackMe — Global İlk %8", "Platform", "Seviye 8 · 6.014 puan · 52 oda · 11 rozet · Silver League · En uzun seri 21 gün · CyberSecurity101 %74", new DateTime(2026, 12, 1), 7),
                belge("Hack The Box — Seviye 5", "Platform", "4 HTB Academy modülü (Introduction to Academy, Web Requests, Introduction to Web Applications dahil)", new DateTime(2026, 12, 1), 8),
                belge("RoboKod", "Sergi", "Takım arkadaşımla geliştirdiğimiz robotik projeyi sergiledik.", new DateTime(2024, 6, 6), 9),
                belge("TÜBİTAK 4006 Bilim Fuarı — Görevli Öğrenci", "Bilim Fuarı", "07.05.2024 (Belge no: H23B293) ve 21.05.2025 (Belge no: J24B023)", new DateTime(2025, 5, 21), 10),
                belge("Mağara Jam 2023", "Game Jam", "Okulumuz adına 5 kişilik bir ekip kurarak 48 saatte sıfırdan oyun geliştirme maratonuna katıldım.", new DateTime(2023, 11, 16), 11),
                belge("İngilizce B2 Seviye Sertifikası", "Dil", "İngiliz Kültür Yabancı Dil Kursu · CEFR B2", new DateTime(2023, 8, 1), 12)
            });
        }

        private void AdminEkle(PortfoyContext context)
        {
            // Varsayılan giriş: admin / Admin123!  (şifre hash'lenerek kaydedilir)
            context.AdminKullanicilar.Add(new AdminKullanici
            {
                KullaniciAdi = "admin",
                SifreHash = SifreHasher.Hashle("Admin123!")
            });
        }
    }
}
