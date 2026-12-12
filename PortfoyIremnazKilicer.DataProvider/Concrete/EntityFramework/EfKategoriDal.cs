using System.Collections.Generic;
using System.Linq;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DTO;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    public class EfKategoriDal : EfEntityRepositoryBase<Kategori>, IKategoriDal
    {
        public List<KategoriDTO> GetKategorilerProjeSayisiyla(bool sadeceAktifler)
        {
            IQueryable<Kategori> sorgu = _dbSet;
            if (sadeceAktifler)
                sorgu = sorgu.Where(k => k.AktifMi);

            // k.Projeler.Count() -> SQL'de alt sorgu (COUNT). Projeler belleğe çekilmez.
            return sorgu
                .OrderBy(k => k.SiraNo).ThenBy(k => k.Ad)
                .Select(k => new KategoriDTO
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Aciklama = k.Aciklama,
                    SiraNo = k.SiraNo,
                    ProjeSayisi = k.Projeler.Count(p => !sadeceAktifler || p.AktifMi),
                    AktifMi = k.AktifMi
                })
                .ToList();
        }

        public int ProjeSayisi(int kategoriId)
        {
            return _context.Projeler.Count(p => p.KategoriId == kategoriId);
        }
    }
}
