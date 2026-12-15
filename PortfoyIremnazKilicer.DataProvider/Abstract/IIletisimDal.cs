using PortfoyIremnazKilicer.Core.DataAccess.Abstract;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    /// <summary>
    /// IletisimMesaji tablosunun veri erişim sözleşmesi.
    /// Özel bir sorgu gerekmediği için gövdesi boş: Tüm CRUD metotları IEntityRepository&lt;IletisimMesaji&gt;'den gelir.
    /// Yine de ayrı bir interface açıyoruz ki Business katmanı "IIletisimDal" ile konuşsun
    /// ve ileride bu tabloya özel metot eklemek gerekirse sadece buraya eklensin.
    /// </summary>
    public interface IIletisimDal : IEntityRepository<IletisimMesaji>
    {
    }
}
