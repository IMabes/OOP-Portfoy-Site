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
    /// <summary>
    /// Proje iş kuralları (derste: ProductManager).
    ///   : DisposableBase -> Dispose Design Pattern (arkadaki Dal'ı kapatır)
    ///   , IProjeService  -> UI'ın tanıdığı sözleşmeyi implement eder
    /// </summary>
    public class ProjeManager : DisposableBase, IProjeService
    {
        // Alanın TİPİ interface (IProjeDal), içindeki NESNE somut sınıf (EfProjeDal).
        // Manager, EF'i değil sadece sözleşmeyi tanır.
        private readonly IProjeDal _projeDal;
        private readonly ProjeValidator _validator = new ProjeValidator();

        /// <summary>
        /// UI'ın kullandığı parametresiz CONSTRUCTOR.
        /// ": this(new EfProjeDal())" -> Aşağıdaki diğer constructor'ı EfProjeDal nesnesiyle çağırır (constructor zinciri).
        /// Somut sınıfın (EfProjeDal) adı projede SADECE bu satırda geçer; ProjeManager'ın geri kalanı
        /// sadece IProjeDal interface'ini tanır. Veri erişimi değişirse yalnız bu satır değişir.
        /// </summary>
        public ProjeManager() : this(new EfProjeDal())
        {
        }

        /// <summary>
        /// Asıl CONSTRUCTOR: Dal'ı dışarıdan interface olarak alır (Constructor Injection).
        /// Test yazarken sahte bir IProjeDal verilerek veritabanı olmadan da çalıştırılabilir.
        /// </summary>
        public ProjeManager(IProjeDal projeDal)
        {
            _projeDal = projeDal;
        }

        public IslemSonucu<List<ProjeDTO>> GetirTumu(bool sadeceAktifler)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return IslemSonucu<List<ProjeDTO>>.Basari(_projeDal.GetProjeDetaylari(sadeceAktifler));
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "ProjeManager.GetirTumu");
                return IslemSonucu<List<ProjeDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                // Hata olsa da olmasa da çalışır: işlem süresini kaydeder.
                IslemKaydi.Yaz("ProjeManager.GetirTumu", sure);
            }
        }

        public IslemSonucu<List<ProjeDTO>> GetirKategoriyeGore(int kategoriId, bool sadeceAktifler)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return IslemSonucu<List<ProjeDTO>>.Basari(_projeDal.GetProjeDetaylari(sadeceAktifler, kategoriId));
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "ProjeManager.GetirKategoriyeGore");
                return IslemSonucu<List<ProjeDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("ProjeManager.GetirKategoriyeGore", sure);
            }
        }

        public IslemSonucu<ProjeDTO> GetirById(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                Proje proje = _projeDal.GetById(id);
                if (proje == null)
                    return IslemSonucu<ProjeDTO>.Hata(Mesajlar.KayitBulunamadi);

                return IslemSonucu<ProjeDTO>.Basari(DtoyaCevir(proje));
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "ProjeManager.GetirById");
                return IslemSonucu<ProjeDTO>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("ProjeManager.GetirById", sure);
            }
        }

        public IslemSonucu Ekle(ProjeDTO dto)
        {
            // 1) Validation: try'ın DIŞINDA. Hatalı veri için veritabanına hiç gidilmez.
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                // 2) DTO -> Entity dönüşümü ve kayıt.
                Proje proje = new Proje();
                EntityyeAktar(dto, proje);
                _projeDal.Add(proje);
                return IslemSonucu.Basari(Mesajlar.EklemeBasarili);
            }
            catch (Exception ex)
            {
                // 3) Hata kullanıcıya sarı ekran olarak gitmez; kaydedilir, sade mesaj döner.
                HataKaydedici.Kaydet(ex, "ProjeManager.Ekle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                // 4) Her durumda çalışır.
                IslemKaydi.Yaz("ProjeManager.Ekle", sure);
            }
        }

        public IslemSonucu Guncelle(ProjeDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                // Önce mevcut kayıt çekilir: OlusturmaTarihi gibi formda olmayan alanlar korunur.
                Proje proje = _projeDal.GetById(dto.Id);
                if (proje == null)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                EntityyeAktar(dto, proje);
                _projeDal.Update(proje);
                return IslemSonucu.Basari(Mesajlar.GuncellemeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "ProjeManager.Guncelle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("ProjeManager.Guncelle", sure);
            }
        }

        public IslemSonucu Sil(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                if (_projeDal.Delete(id) == 0)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                return IslemSonucu.Basari(Mesajlar.SilmeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "ProjeManager.Sil");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("ProjeManager.Sil", sure);
            }
        }

        // ---------- Entity <-> DTO dönüşümleri ----------

        private static ProjeDTO DtoyaCevir(Proje p)
        {
            return new ProjeDTO
            {
                Id = p.Id,
                Baslik = p.Baslik,
                Aciklama = p.Aciklama,
                Teknolojiler = p.Teknolojiler,
                Rol = p.Rol,
                Durum = p.Durum,
                Link = p.Link,
                SiraNo = p.SiraNo,
                KategoriId = p.KategoriId,
                AktifMi = p.AktifMi
            };
        }

        // Id ve OlusturmaTarihi'ne dokunmaz: Bunları kullanıcı değil sistem belirler.
        private static void EntityyeAktar(ProjeDTO dto, Proje p)
        {
            p.Baslik = dto.Baslik.Trim();
            p.Aciklama = dto.Aciklama.Trim();
            p.Teknolojiler = dto.Teknolojiler;
            p.Rol = dto.Rol;
            p.Durum = dto.Durum;
            p.Link = string.IsNullOrWhiteSpace(dto.Link) ? null : dto.Link.Trim();
            p.SiraNo = dto.SiraNo;
            p.KategoriId = dto.KategoriId;
            p.AktifMi = dto.AktifMi;
        }

        /// <summary>
        /// Dispose pattern: Manager kapanınca arkasındaki Dal'ı (ve onun veritabanı bağlantısını) kapatır.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _projeDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
