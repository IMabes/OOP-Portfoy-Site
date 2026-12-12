using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.DTO;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    /// <summary>
    /// Proje tablosunun veri erişim sözleşmesi (derste: IProductDal).
    /// IRepository&lt;Proje&gt;'den miras aldığı için GetAll, GetById, Add, Update, Delete
    /// gibi CRUD metotlarını otomatik olarak içerir; burada sadece projeye ÖZEL metotlar eklenir.
    ///
    /// Bu interface'i iki sınıf uygular (implement eder):
    ///   EfProjeDal      -> Entity Framework ile
    ///   AdoNetProjeDal  -> ADO.NET (SqlCommand) ile
    /// </summary>
    public interface IProjeDal : IRepository<Proje>
    {
        // Bir kategorideki projeler (derste: GetAllByCategoryId).
        List<Proje> GetAllByKategoriId(int kategoriId);

        // Projeleri kategori adıyla birlikte (JOIN) DTO olarak getirir.
        // kategoriId null ise tüm kategoriler.
        List<ProjeDTO> GetProjeDetaylari(bool sadeceAktifler, int? kategoriId = null);
    }
}
