using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.DTO;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Abstract
{
    public interface IKategoriDal : IRepository<Kategori>
    {
        // Her kategoriyi içindeki proje sayısıyla getirir.
        List<KategoriDTO> GetKategorilerProjeSayisiyla(bool sadeceAktifler);

        // Kategorideki proje sayısı (silme kuralı için).
        int ProjeSayisi(int kategoriId);
    }
}
