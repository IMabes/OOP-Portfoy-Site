using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.DataAccess.Abstract;
using PortfoyIremnazKilicer.DTO.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    public interface IKategoriDal : IEntityRepository<Kategori>
    {
        // Her kategoriyi içindeki proje sayısıyla getirir.
        List<KategoriDTO> GetKategorilerProjeSayisiyla(bool sadeceAktifler);

        // Kategorideki proje sayısı (silme kuralı için).
        int ProjeSayisi(int kategoriId);
    }
}
