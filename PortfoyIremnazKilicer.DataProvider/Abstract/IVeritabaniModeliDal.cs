using System;
using System.Collections.Generic;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    /// <summary>
    /// Veritabanının MODELİNİ (tablolar, kolonlar, ilişkiler) okumak için sözleşme.
    /// Yönetim panelindeki "Veritabanı Modeli" sayfası bunu kullanır.
    /// </summary>
    public interface IVeritabaniModeliDal : IDisposable
    {
        string VeritabaniAdi();
        string SunucuAdi();
        List<TabloBilgisiDTO> TablolariGetir();

        // EF modelini .edmx (Entity Data Model) dosyası olarak üretir; Visual Studio'da diyagram olarak açılır.
        string EdmxUret();
    }
}
