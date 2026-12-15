using System;
using System.Collections.Generic;
using System.Diagnostics;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Helpers;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Concrete
{
    /// <summary>
    /// Yönetim panelindeki "Veritabanı Modeli" sayfasının servisi:
    /// Tabloları, kolonları, PK/FK bilgisini ve kayıt sayılarını verir; .edmx diyagram dosyası üretir.
    /// </summary>
    public class VeritabaniModeliManager : DisposableBase, IVeritabaniModeliService
    {
        private readonly IVeritabaniModeliDal _modelDal;

        public VeritabaniModeliManager() : this(new EfVeritabaniModeliDal())
        {
        }

        public VeritabaniModeliManager(IVeritabaniModeliDal modelDal)
        {
            _modelDal = modelDal;
        }

        public IslemSonucu<List<TabloBilgisiDTO>> TablolariGetir()
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return IslemSonucu<List<TabloBilgisiDTO>>.Basari(_modelDal.TablolariGetir());
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "VeritabaniModeliManager.TablolariGetir");
                return IslemSonucu<List<TabloBilgisiDTO>>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("VeritabaniModeliManager.TablolariGetir", sure);
            }
        }

        public string BaglantiBilgisi()
        {
            try
            {
                return _modelDal.SunucuAdi() + " / " + _modelDal.VeritabaniAdi();
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "VeritabaniModeliManager.BaglantiBilgisi");
                return "-";
            }
        }

        public IslemSonucu<string> EdmxUret()
        {
            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                return IslemSonucu<string>.Basari(_modelDal.EdmxUret());
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "VeritabaniModeliManager.EdmxUret");
                return IslemSonucu<string>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("VeritabaniModeliManager.EdmxUret", sure);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _modelDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
