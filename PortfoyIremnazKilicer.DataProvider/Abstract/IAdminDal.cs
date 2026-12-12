using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    /// <summary>
    /// AdminKullanici tablosunun veri erişim sözleşmesi.
    /// Özel bir sorgu gerekmediği için gövdesi boş: Tüm CRUD metotları IRepository&lt;AdminKullanici&gt;'den gelir.
    /// Yine de ayrı bir interface açıyoruz ki Business katmanı "IAdminDal" ile konuşsun
    /// ve ileride bu tabloya özel metot eklemek gerekirse sadece buraya eklensin.
    /// </summary>
    public interface IAdminDal : IRepository<AdminKullanici>
    {
    }
}
