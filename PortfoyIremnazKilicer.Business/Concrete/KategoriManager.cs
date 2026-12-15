using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public class KategoriManager : DisposableBase, IKategoriService
    {
        private readonly IKategoriDal _kategoriDal;
        private readonly KategoriValidator _validator = new KategoriValidator();

        public KategoriManager() : this(new EfKategoriDal())
        {
        }

        public KategoriManager(IKategoriDal kategoriDal)
        {
            _kategoriDal = kategoriDal;
        }

        public IslemSonucu<List<KategoriDTO>> GetirTumu(bool sadeceAktifler)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return IslemSonucu<List<KategoriDTO>>.Basari(_kategoriDal.GetKategorilerProjeSayisiyla(sadeceAktifler));
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "KategoriManager.GetirTumu");
                return IslemSonucu<List<KategoriDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("KategoriManager.GetirTumu", sure);
            }
        }

        public IslemSonucu<KategoriDTO> GetirById(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Kategori k = _kategoriDal.GetById(id);
                if (k == null)
                    return IslemSonucu<KategoriDTO>.Hata(Mesajlar.KayitBulunamadi);

                return IslemSonucu<KategoriDTO>.Basari(new KategoriDTO
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Aciklama = k.Aciklama,
                    SiraNo = k.SiraNo,
                    AktifMi = k.AktifMi
                });
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "KategoriManager.GetirById");
                return IslemSonucu<KategoriDTO>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("KategoriManager.GetirById", sure);
            }
        }

        public IslemSonucu Ekle(KategoriDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                // İş kuralı: Aynı isimde ikinci kategori olmasın. Say() -> SQL COUNT.
                string ad = dto.Ad.Trim();
                if (_kategoriDal.Say(k => k.Ad == ad) > 0)
                    return IslemSonucu.Hata("Bu isimde bir kategori zaten var.");

                _kategoriDal.Add(new Kategori
                {
                    Ad = ad,
                    Aciklama = dto.Aciklama,
                    SiraNo = dto.SiraNo,
                    AktifMi = dto.AktifMi
                });
                return IslemSonucu.Basari(Mesajlar.EklemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "KategoriManager.Ekle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("KategoriManager.Ekle", sure);
            }
        }

        public IslemSonucu Guncelle(KategoriDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Kategori k = _kategoriDal.GetById(dto.Id);
                if (k == null)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                string ad = dto.Ad.Trim();
                if (_kategoriDal.Say(x => x.Ad == ad && x.Id != dto.Id) > 0)
                    return IslemSonucu.Hata("Bu isimde başka bir kategori var.");

                k.Ad = ad;
                k.Aciklama = dto.Aciklama;
                k.SiraNo = dto.SiraNo;
                k.AktifMi = dto.AktifMi;
                _kategoriDal.Update(k);
                return IslemSonucu.Basari(Mesajlar.GuncellemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "KategoriManager.Guncelle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("KategoriManager.Guncelle", sure);
            }
        }

        public IslemSonucu Sil(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                // İş kuralı: İçinde proje olan kategori silinemez.
                int projeSayisi = _kategoriDal.ProjeSayisi(id);
                if (projeSayisi > 0)
                    return IslemSonucu.Hata("Bu kategoride " + projeSayisi
                        + " proje var. Önce projeleri başka kategoriye taşıyın veya silin.");

                if (_kategoriDal.Delete(id) == 0)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                return IslemSonucu.Basari(Mesajlar.SilmeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "KategoriManager.Sil");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("KategoriManager.Sil", sure);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _kategoriDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
