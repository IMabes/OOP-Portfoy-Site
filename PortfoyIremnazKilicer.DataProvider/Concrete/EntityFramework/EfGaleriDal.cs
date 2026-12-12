using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    /// <summary>
    /// IGaleriDal'ın Entity Framework ile yazılmış hali.
    /// Kendine ait tek satır kodu yok: Tüm CRUD metotları EfEntityRepositoryBase'den miras gelir.
    /// </summary>
    public class EfGaleriDal : EfEntityRepositoryBase<Galeri>, IGaleriDal
    {
    }
}
