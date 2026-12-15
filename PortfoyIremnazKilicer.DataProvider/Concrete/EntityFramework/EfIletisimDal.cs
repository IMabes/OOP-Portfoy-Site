using PortfoyIremnazKilicer.Core.DataAccess.Concrete.EntityFramework;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.Context;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    /// <summary>
    /// IIletisimDal'ın Entity Framework ile yazılmış hali.
    /// Kendine ait tek satır kodu yok: Tüm CRUD metotları Core'daki EfRepositoryBase'den miras gelir.
    /// </summary>
    public class EfIletisimDal : EfRepositoryBase<IletisimMesaji, PortfoyContext>, IIletisimDal
    {
    }
}
