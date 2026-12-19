using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FluentValidation.Results;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Helpers;
using PortfoyIremnazKilicer.Business.ValidationRules;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework;
using PortfoyIremnazKilicer.DTO.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.Business.Concrete
{
    public class HakkimdaManager : DisposableBase, IHakkimdaService
    {
        private readonly IHakkimdaDal _hakkimdaDal;
        private readonly HakkimdaValidator _validator = new HakkimdaValidator();

        public HakkimdaManager() : this(new EfHakkimdaDal())
        {
        }

        public HakkimdaManager(IHakkimdaDal hakkimdaDal)
        {
            _hakkimdaDal = hakkimdaDal;
        }

        public IslemSonucu<HakkimdaDTO> Getir()
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Hakkimda h = _hakkimdaDal.GetAll().FirstOrDefault();   // Tabloda tek satır var.
                if (h == null)
                    return IslemSonucu<HakkimdaDTO>.Hata(Mesajlar.KayitBulunamadi);

                return IslemSonucu<HakkimdaDTO>.Basari(new HakkimdaDTO
                {
                    Id = h.Id,
                    AdSoyad = h.AdSoyad,
                    Unvan = h.Unvan,
                    KisaBio = h.KisaBio,
                    Detay = h.Detay,
                    Okul = h.Okul,
                    Bolum = h.Bolum,
                    Sinif = h.Sinif,
                    Gno = h.Gno,
                    Sehir = h.Sehir,
                    Email = h.Email,
                    FotografYolu = h.FotografYolu,
                    GithubUrl = h.GithubUrl,
                    LinkedinUrl = h.LinkedinUrl,
                    InstagramUrl = h.InstagramUrl,
                    TryHackMeUrl = h.TryHackMeUrl,
                    YeteneklerMetni = h.Yetenekler,
                    DeneyimlerMetni = h.Deneyimler,

                    // Entity'de düz metin, DTO'da ekrana hazır liste: DTO ile Entity'nin farkı.
                    YetenekGruplari = YetenekleriAyristir(h.Yetenekler),
                    DeneyimListesi = DeneyimleriAyristir(h.Deneyimler)
                });
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "HakkimdaManager.Getir");
                return IslemSonucu<HakkimdaDTO>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("HakkimdaManager.Getir", sure);
            }
        }

        public IslemSonucu Guncelle(HakkimdaDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Hakkimda h = _hakkimdaDal.GetById(dto.Id);
                if (h == null)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                h.AdSoyad = dto.AdSoyad.Trim();
                h.Unvan = dto.Unvan;
                h.KisaBio = dto.KisaBio;
                h.Detay = dto.Detay;
                h.Okul = dto.Okul;
                h.Bolum = dto.Bolum;
                h.Sinif = dto.Sinif;
                h.Gno = dto.Gno;
                h.Sehir = dto.Sehir;
                h.Email = dto.Email.Trim();
                h.FotografYolu = dto.FotografYolu;
                h.Yetenekler = dto.YeteneklerMetni;
                h.Deneyimler = dto.DeneyimlerMetni;
                h.GithubUrl = dto.GithubUrl;
                h.LinkedinUrl = dto.LinkedinUrl;
                h.InstagramUrl = dto.InstagramUrl;
                h.TryHackMeUrl = dto.TryHackMeUrl;

                _hakkimdaDal.Update(h);
                return IslemSonucu.Basari(Mesajlar.GuncellemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "HakkimdaManager.Guncelle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("HakkimdaManager.Guncelle", sure);
            }
        }

        // "Güvenlik: CTF, OSINT" -> { Baslik = "Güvenlik", Etiketler = ["CTF","OSINT"] }
        private static List<YetenekGrubuDTO> YetenekleriAyristir(string metin)
        {
            List<YetenekGrubuDTO> liste = new List<YetenekGrubuDTO>();
            foreach (string satir in Satirlar(metin))
            {
                int ikiNokta = satir.IndexOf(':');
                if (ikiNokta <= 0)
                    continue;

                liste.Add(new YetenekGrubuDTO
                {
                    Baslik = satir.Substring(0, ikiNokta).Trim(),
                    Etiketler = satir.Substring(ikiNokta + 1)
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(e => e.Trim())
                        .Where(e => e.Length > 0)
                        .ToList()
                });
            }
            return liste;
        }

        // "Tarih | Pozisyon | Kurum | Tür | Açıklama" -> DeneyimSatiriDTO (Tür ve Açıklama isteğe bağlı)
        private static List<DeneyimSatiriDTO> DeneyimleriAyristir(string metin)
        {
            List<DeneyimSatiriDTO> liste = new List<DeneyimSatiriDTO>();
            foreach (string satir in Satirlar(metin))
            {
                string[] parca = satir.Split('|');
                if (parca.Length < 3 || parca.Length > 5)
                    continue;

                liste.Add(new DeneyimSatiriDTO
                {
                    Tarih = parca[0].Trim(),
                    Pozisyon = parca[1].Trim(),
                    Kurum = parca[2].Trim(),
                    Tur = parca.Length > 3 ? parca[3].Trim() : "",
                    Aciklama = parca.Length > 4 ? parca[4].Trim() : ""
                });
            }
            return liste;
        }

        private static IEnumerable<string> Satirlar(string metin)
        {
            return (metin ?? "")
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _hakkimdaDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
