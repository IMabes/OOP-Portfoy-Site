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
                Unvan = "Bilgisayar Programcılığı Öğrencisi | Siber Güvenlik",
                KisaBio = "Siber güvenlik ve ağ güvenliği alanında kendini geliştiren, bu alanda staj arayan bir öğrenciyim.",
                Detay = "Manisa Celal Bayar Üniversitesi Bilgisayar Programcılığı 2. sınıf öğrencisiyim. "
                      + "Ağ temelleri, Linux, log analizi ve SOC alarm analizi üzerine çalışıyorum. "
                      + "CTF ve OSINT ile pratik yapıyor, Python ile güvenlik araçları geliştiriyorum. "
                      + "XRLab siber güvenlik ekibinde ARİA projesinin ağ ve cihaz güvenliğinden sorumluyum: "
                      + "MQTT over TLS, cihaz sertifikaları ve onaylanan işlemlerin denetim kayıtları.",
                Okul = "Manisa Celal Bayar Üniversitesi",
                Bolum = "Bilgisayar Programcılığı (Ön Lisans)",
                Sinif = "2. Sınıf",
                Gno = 3.45m,
                Sehir = "İzmir",
                Email = "iremnazkilicer.dev@gmail.com",
                FotografYolu = "/Content/img/profil.jpg",

                // Her satır bir yetenek grubu: "Başlık: etiket, etiket, ..."
                Yetenekler = string.Join("\n", new[]
                {
                    "Güvenlik: CTF, OSINT, Log Analizi, SOC Alarm Analizi, IDS, Web Güvenliği, Dijital Adli Bilişim (Temel), 2FA, API Key ve Rate Limiting",
                    "Ağ ve Sistemler: TCP/IP, HTTP, Linux, Docker, MQTT/TLS, Cihaz Sertifikaları, Git",
                    "Programlama: Python, C++, C#, JavaScript, PHP, Solidity, Node.js, FastAPI, Flask, .NET WinForms, SQL",
                    "IoT: ESP32, ESP32-CAM, RFID MFRC522, OTA, FreeRTOS",
                    "Yapay Zeka: LLM/VLM Entegrasyonu, Ollama, RAG, DeepFace, Bilgisayarlı Görü",
                    "3D ve XR: Blender, Unity, Heykel Modelleme"
                }),

                // Her satır bir deneyim: "Tarih | Pozisyon | Kurum"
                // NOT: Sitede sadece yıl yazan kayıtlarda yıl kullanıldı.
                Deneyimler = string.Join("\n", new[]
                {
                    "Kas 2026 - Devam ediyor | Aday Öğrenci | Türkiye Siber Vatan Programı 2027 (Manisa)",
                    "Tem 2026 - Devam ediyor | 3D Sanatçı (heykel modelleme) | AIGAI VR Projesi",
                    "2026 - Devam ediyor | Bağımsız IoT ve Yapay Zeka Araştırmacısı | Bireysel",
                    "Eki 2025 - Devam ediyor | Siber Güvenlik Ekip Üyesi (ARİA) | MCBÜ XRLab",
                    "Eyl 2026 | Stand Görevlisi | 95. İzmir Enternasyonal Fuarı",
                    "Nis 2026 | Atölye Eğitmeni | XRLab Community Talks",
                    "Nis 2026 | Gönüllü | İnci Vakfı #BirlikteMümkün",
                    "2025 | Kurucu Ortak | Cassandra Siber Güvenlik Topluluğu"
                }),

                GithubUrl = "https://github.com/IMabes",
                LinkedinUrl = "https://www.linkedin.com/in/iremnaz-kilicer",
                InstagramUrl = "https://www.instagram.com/irembytes",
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
            // hem de KategoriId foreign key'ini kendisi doldurur.
            context.Projeler.AddRange(new List<Proje>
            {
                new Proje { SiraNo = 1, Kategori = iot, Baslik = "ARİA",
                    Aciklama = "Fabrikalar için Türkçe konuşan asistan. 3 kişilik ekipte IoT ve güvenlik tarafını üstleniyorum.",
                    Teknolojiler = "MQTT/TLS, ESP32, FastAPI, TimescaleDB, Docker, LLM/VLM", Rol = "IoT ve Güvenlik", Durum = "Devam ediyor" },
                new Proje { SiraNo = 2, Kategori = iot, Baslik = "SecureRoom AI",
                    Aciklama = "RFID kart ve yüz doğrulaması ile çalışan geçiş kontrol sistemi.",
                    Teknolojiler = "ESP32, MFRC522, Flask, SQLite, DeepFace", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/rfid-personel-takip-sistemi" },
                new Proje { SiraNo = 3, Kategori = guvenlik, Baslik = "Web Log Analyzer & Mini IDS",
                    Aciklama = "Web sunucusu loglarından SQLi, XSS, dizin gezinme ve brute force saldırılarını tespit eden Python aracı.",
                    Teknolojiler = "Python", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Web-Log-Analyzer---Mini-IDS" },
                new Proje { SiraNo = 4, Kategori = guvenlik, Baslik = "Hoacking",
                    Aciklama = "Quiz ve yönetim paneli içeren siber güvenlik eğitim platformu.",
                    Teknolojiler = "Node.js, Express, MySQL, Helmet, Rate Limiting", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Hoacking" },
                new Proje { SiraNo = 5, Kategori = yazilim, Baslik = "PotLife",
                    Aciklama = "Boya karışım kayıtları ve pot-life (kullanım ömrü) takibi için masaüstü uygulaması. DataWitches ekibi.",
                    Teknolojiler = "C#, .NET Framework 4.8, WinForms, SQLite", Rol = "Ekip Üyesi", Durum = "Devam ediyor" },
                new Proje { SiraNo = 6, Kategori = xr, Baslik = "Aigai VR",
                    Aciklama = "Antik kentin sanal gerçeklikte yeniden canlandırılması. Heykellerin modellemesini yaptım.",
                    Teknolojiler = "Unity, Blender", Rol = "3D Sanatçı", Durum = "Devam ediyor",
                    Link = "https://www.instagram.com/aigaivrprojesi" },
                new Proje { SiraNo = 7, Kategori = yz, Baslik = "Local AI Chat",
                    Aciklama = "Ollama ve mini-RAG kullanan, internetsiz çalışan Türkçe sohbet uygulaması.",
                    Teknolojiler = "FastAPI, Ollama, RAG", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Local-Ai-Chat" },
                new Proje { SiraNo = 8, Kategori = iot, Baslik = "ESP32 Cookbook",
                    Aciklama = "Wi-Fi, MQTT, OTA ve FreeRTOS konularını kapsayan ESP32 kod örnekleri koleksiyonu.",
                    Teknolojiler = "ESP32, MQTT, OTA, FreeRTOS", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/esp32_cookbook" },
                new Proje { SiraNo = 9, Kategori = yz, Baslik = "Yapay Zeka ve Bilgisayarlı Görü Çalışmaları",
                    Aciklama = "Levenshtein, kosinüs benzerliği ve bulanık mantık gibi algoritmaların yeniden yazılmış örnekleri.",
                    Teknolojiler = "Python, NumPy", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/YapayZekaveBilgisayarliGoru" },
                new Proje { SiraNo = 10, Kategori = blockchain, Baslik = "Solidity Akıllı Sözleşme Alıştırmaları",
                    Aciklama = "OpenZeppelin ile ERC20 token ve escrow (emanet) sözleşmeleri.",
                    Teknolojiler = "Solidity, OpenZeppelin", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/Solidity-Learning" },
                new Proje { SiraNo = 11, Kategori = yazilim, Baslik = "Akıllı Üretim ve İş Takip Sistemi",
                    Aciklama = "Küçük üreticiler için iş emri ve üretim takibi yapan web uygulaması.",
                    Teknolojiler = "PHP, SQL", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/AkilliUretimVeIsTakipEmri" },
                new Proje { SiraNo = 12, Kategori = yazilim, Baslik = "MirrorStudio",
                    Aciklama = "2024 yılında hazırlanan kurumsal web sitesi.",
                    Teknolojiler = "HTML, CSS, JavaScript", Rol = "Geliştirici", Durum = "Tamamlandı",
                    Link = "https://github.com/IMabes/MirrorStudio" }
            });
        }

        private void GaleriEkle(PortfoyContext context)
        {
            // Sertifikalar galeri kaydı olarak tutulur. Görselleri yönetim panelinden yüklenebilir.
            // NOT: Sitede sadece ay/yıl ya da sadece yıl olan kayıtlarda gün olarak 1 kullanıldı.
            Func<string, string, string, DateTime, int, Galeri> sertifika = (baslik, kurum, aciklama, tarih, sira) =>
                new Galeri { Tur = "Sertifika", Baslik = baslik, Aciklama = string.IsNullOrEmpty(kurum) ? aciklama : kurum + (aciklama == null ? "" : " — " + aciklama), Tarih = tarih, SiraNo = sira };

            context.Galeri.AddRange(new List<Galeri>
            {
                sertifika("Siber Vatan 2026 CTF Seçme Sınavı", "Siber Vatan", "6350 puan, İzmir 57.lik.", new DateTime(2025, 12, 1), 1),
                sertifika("TryHackMe", "TryHackMe", "Dünyada ilk %8, 52 oda, 11 rozet.", new DateTime(2026, 12, 1), 2),
                sertifika("Hack The Box", "Hack The Box", "Seviye 5, 4 Academy modülü.", new DateTime(2026, 12, 1), 3),
                sertifika("Hack The Boo 2025 CTF", "Hack The Box", "Katılım.", new DateTime(2025, 10, 1), 4),
                sertifika("Ağ Temelleri Atölyesi Sertifikası", null, null, new DateTime(2026, 10, 1), 5),
                sertifika("NoSQL Veritabanları Atölyesi Sertifikası", null, null, new DateTime(2026, 5, 1), 6),
                sertifika("OTGET Game Jam 3", "Ekinoks Takımı", "Dünya ve karakter çizimleri.", new DateTime(2026, 4, 1), 7),
                sertifika("Gönüllülük Sertifikası", "İnci Vakfı", null, new DateTime(2026, 4, 1), 8),
                sertifika("TÜBİTAK 4006 Bilim Fuarı", "TÜBİTAK", "2024 ve 2025'te öğrenci gönüllüsü.", new DateTime(2025, 5, 1), 9),
                sertifika("RoboKod Robotik Sergisi", null, null, new DateTime(2024, 6, 1), 10),
                sertifika("Mağara Jam 2023", null, "5 kişilik takım.", new DateTime(2023, 1, 1), 11),
                sertifika("İngilizce B2 Sertifikası", null, null, new DateTime(2023, 8, 1), 12)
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
