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
    public class IletisimManager : DisposableBase, IIletisimService
    {
        private readonly IIletisimDal _iletisimDal;
        private readonly IletisimMesajiValidator _validator = new IletisimMesajiValidator();

        public IletisimManager() : this(new EfIletisimDal())
        {
        }

        public IletisimManager(IIletisimDal iletisimDal)
        {
            _iletisimDal = iletisimDal;
        }

        public IslemSonucu Gonder(IletisimMesajiDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return ValidationYardimcisi.HataSonucu(sonuc);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                _iletisimDal.Add(new IletisimMesaji
                {
                    AdSoyad = dto.AdSoyad.Trim(),
                    Email = dto.Email.Trim(),
                    Konu = dto.Konu.Trim(),
                    Mesaj = dto.Mesaj.Trim(),
                    OkunduMu = false
                });
                return IslemSonucu.Basari(Mesajlar.MesajGonderildi);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "IletisimManager.Gonder");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("IletisimManager.Gonder", sure);
            }
        }

        public IslemSonucu<List<IletisimMesajiDTO>> GetirTumu()
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                List<IletisimMesajiDTO> liste = _iletisimDal.GetAll()
                    .OrderBy(m => m.OkunduMu)
                    .ThenByDescending(m => m.OlusturmaTarihi)
                    .Select(m => new IletisimMesajiDTO
                    {
                        Id = m.Id,
                        AdSoyad = m.AdSoyad,
                        Email = m.Email,
                        Konu = m.Konu,
                        Mesaj = m.Mesaj,
                        OkunduMu = m.OkunduMu,
                        Tarih = m.OlusturmaTarihi
                    })
                    .ToList();
                return IslemSonucu<List<IletisimMesajiDTO>>.Basari(liste);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "IletisimManager.GetirTumu");
                return IslemSonucu<List<IletisimMesajiDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("IletisimManager.GetirTumu", sure);
            }
        }

        public IslemSonucu OkunduIsaretle(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                IletisimMesaji m = _iletisimDal.GetById(id);
                if (m == null)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);

                m.OkunduMu = true;
                _iletisimDal.Update(m);
                return IslemSonucu.Basari("Mesaj okundu olarak işaretlendi.");
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "IletisimManager.OkunduIsaretle");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("IletisimManager.OkunduIsaretle", sure);
            }
        }

        public IslemSonucu Sil(int id)
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                if (_iletisimDal.Delete(id) == 0)
                    return IslemSonucu.Hata(Mesajlar.KayitBulunamadi);
                return IslemSonucu.Basari(Mesajlar.SilmeBasarili);
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "IletisimManager.Sil");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("IletisimManager.Sil", sure);
            }
        }

        public int OkunmamisSayisi()
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return _iletisimDal.Say(m => !m.OkunduMu);   // SQL COUNT
            }
            catch (Exception ex)
            {
                // Menüdeki rozet için kritik değil: hata olursa 0 göster, sayfa çökmesin.
                HataKaydedici.Kaydet(ex, "IletisimManager.OkunmamisSayisi");
                return 0;
            }
            finally
            {
                IslemKaydi.Yaz("IletisimManager.OkunmamisSayisi", sure);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _iletisimDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
