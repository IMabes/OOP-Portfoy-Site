using System;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    /// <summary>
    /// Hakkımda tek satırlık bir tablo: Ekle/Sil yok, sadece Getir ve Güncelle.
    /// Bu yüzden ICrudService'i miras ALMAZ (Interface Segregation prensibi).
    /// </summary>
    public interface IHakkimdaService : IDisposable
    {
        IslemSonucu<HakkimdaDTO> Getir();
        IslemSonucu Guncelle(HakkimdaDTO dto);
    }
}
