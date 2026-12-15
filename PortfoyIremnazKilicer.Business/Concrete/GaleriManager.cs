using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
    public class GaleriManager : DisposableBase, IGaleriService
    {
        private const int MaksimumGorselBoyutu = 3 * 1024 * 1024;   // 3 MB

        private readonly IGaleriDal _galeriDal;
        private readonly GaleriValidator _validator = new GaleriValidator();

        public GaleriManager() : this(new EfGaleriDal())
        {
        }

        public GaleriManager(IGaleriDal galeriDal)
        {
            _galeriDal = galeriDal;
        }

        public IslemSonucu<List<GaleriDTO>> GetirTumu(bool sadeceAktifler)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                List<Galeri> liste = sadeceAktifler ? _galeriDal.GetAll(g => g.AktifMi) : _galeriDal.GetAll();
                List<GaleriDTO> sonuc = liste
                    .OrderBy(g => g.SiraNo)
                    .ThenByDescending(g => g.Tarih)
                    .Select(g => DtoyaCevir(g))
                    .ToList();
                return IslemSonucu<List<GaleriDTO>>.Basari(sonuc);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.GetirTumu");
                return IslemSonucu<List<GaleriDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.GetirTumu", sure);
            }
        }

        public IslemSonucu<GaleriDTO> GetirById(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Galeri g = _galeriDal.GetById(id);
                if (g == null)
                    return IslemSonucu<GaleriDTO>.Hata(Mesajlar.KayitBulunamadi);
                return IslemSonucu<GaleriDTO>.Basari(DtoyaCevir(g));
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.GetirById");
                return IslemSonucu<GaleriDTO>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.GetirById", sure);
            }
        }

        public IslemSonucu Ekle(GaleriDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Galeri g = new Galeri();
                EntityyeAktar(dto, g);
                _galeriDal.Add(g);
                return IslemSonucu.Basari(Mesajlar.EklemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.Ekle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.Ekle", sure);
            }
        }

        public IslemSonucu Guncelle(GaleriDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Galeri g = _galeriDal.GetById(dto.Id);
                if (g == null)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                EntityyeAktar(dto, g);
                _galeriDal.Update(g);
                return IslemSonucu.Basari(Mesajlar.GuncellemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.Guncelle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.Guncelle", sure);
            }
        }

        public IslemSonucu Sil(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                if (_galeriDal.Delete(id) == 0)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);
                return IslemSonucu.Basari(Mesajlar.SilmeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.Sil");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.Sil", sure);
            }
        }

        /// <summary>
        /// Görsel yükleme kuralları Business'ta: Sadece jpg/png/webp, en fazla 3 MB.
        /// Dosya adı kullanıcının verdiği addan DEĞİL, yeni bir Guid'den üretilir:
        /// "../../web.config" gibi zararlı adlar ve aynı adlı dosyaların birbirini ezmesi engellenir.
        /// </summary>
        public IslemSonucu<string> GorselKaydet(Stream icerik, string dosyaAdi, int boyutByte, string klasorFizikselYol)
        {
            if (icerik == null || boyutByte == 0)
                return IslemSonucu<string>.Hata("Yüklenecek bir dosya seçilmedi.");
            if (!KuralYardimcisi.GorselUzantisiMi(dosyaAdi))
                return IslemSonucu<string>.Hata("Sadece .jpg, .png veya .webp görseller yüklenebilir.");
            if (boyutByte > MaksimumGorselBoyutu)
                return IslemSonucu<string>.Hata("Görsel en fazla 3 MB olabilir.");

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Directory.CreateDirectory(klasorFizikselYol);
                string yeniAd = Guid.NewGuid().ToString("N") + Path.GetExtension(dosyaAdi).ToLowerInvariant();

                using (FileStream dosya = File.Create(Path.Combine(klasorFizikselYol, yeniAd)))
                {
                    icerik.CopyTo(dosya);
                }
                return IslemSonucu<string>.Basari("/Content/galeri/" + yeniAd, "Görsel yüklendi.");
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "GaleriManager.GorselKaydet");
                return IslemSonucu<string>.Hata("Görsel kaydedilemedi.");
            }
            finally
            {
                IslemKaydi.Yaz("GaleriManager.GorselKaydet", sure);
            }
        }

        private static GaleriDTO DtoyaCevir(Galeri g)
        {
            return new GaleriDTO
            {
                Id = g.Id,
                Baslik = g.Baslik,
                Aciklama = g.Aciklama,
                GorselYolu = g.GorselYolu,
                Tur = g.Tur,
                Tarih = g.Tarih,
                SiraNo = g.SiraNo,
                AktifMi = g.AktifMi
            };
        }

        private static void EntityyeAktar(GaleriDTO dto, Galeri g)
        {
            g.Baslik = dto.Baslik.Trim();
            g.Aciklama = dto.Aciklama;
            g.GorselYolu = string.IsNullOrWhiteSpace(dto.GorselYolu) ? null : dto.GorselYolu.Trim();
            g.Tur = dto.Tur;
            g.Tarih = dto.Tarih;
            g.SiraNo = dto.SiraNo;
            g.AktifMi = dto.AktifMi;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _galeriDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
