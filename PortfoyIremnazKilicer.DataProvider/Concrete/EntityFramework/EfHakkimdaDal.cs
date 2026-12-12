using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    /// <summary>
    /// IHakkimdaDal'ın Entity Framework ile yazılmış hali.
    /// Kendine ait tek satır kodu yok: Tüm CRUD metotları EfEntityRepositoryBase'den miras gelir.
    /// </summary>
    public class EfHakkimdaDal : EfEntityRepositoryBase<Hakkimda>, IHakkimdaDal
    {
    }
}
