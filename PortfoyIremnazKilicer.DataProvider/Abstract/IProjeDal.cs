using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.DataAccess.Abstract;
using PortfoyIremnazKilicer.DTO.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    /// <summary>
    /// Proje tablosunun veri erişim sözleşmesi (derste: IProductDal).
    /// IEntityRepository&lt;Proje&gt;'den miras aldığı için GetAll, GetById, Add, Update, Delete
    /// gibi CRUD metotlarını otomatik olarak içerir; burada sadece projeye ÖZEL metotlar eklenir.
    ///
    /// Bu interface'i EfProjeDal sınıfı Entity Framework ile uygular (implement eder).
    /// </summary>
    public interface IProjeDal : IEntityRepository<Proje>
    {
        // Bir kategorideki projeler (derste: GetAllByCategoryId).
        List<Proje> GetAllByKategoriId(int kategoriId);

        // Projeleri kategori adıyla birlikte (JOIN) DTO olarak getirir.
        // kategoriId null ise tüm kategoriler.
        List<ProjeDTO> GetProjeDetaylari(bool sadeceAktifler, int? kategoriId = null);
    }
}
