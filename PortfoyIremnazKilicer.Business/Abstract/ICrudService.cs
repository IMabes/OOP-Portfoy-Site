using System;
using PortfoyIremnazKilicer.Core.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    /// <summary>
    /// Yönetim panelinde CRUD (ekle / getir / güncelle / sil) işlemleri olan servislerin ORTAK sözleşmesi.
    /// : IDisposable -> Servis, arkasındaki Dal'ı (veritabanı bağlantısını) kapatabilsin;
    ///                  UI tarafında "using (IProjeService servis = new ProjeManager()) { ... }" yazılabilsin.
    /// </summary>
    public interface ICrudService<TDto> : IDisposable
    {
        IslemSonucu<TDto> GetirById(int id);
        IslemSonucu Ekle(TDto dto);
        IslemSonucu Guncelle(TDto dto);
        IslemSonucu Sil(int id);
    }
}
