using System.Collections.Generic;
using System.Linq;
using PortfoyIremnazKilicer.Core.DataAccess.Concrete.EntityFramework;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.Context;
using PortfoyIremnazKilicer.DTO.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    /// <summary>
    /// IProjeDal'ın Entity Framework ile yazılmış hali (derste: EfProductDal / ProductDal).
    ///   : EfRepositoryBase&lt;Proje, PortfoyContext&gt;  -> GetAll, Add, Update, Delete... Core'dan hazır gelir (KALITIM)
    ///   , IProjeDal                          -> Projeye özel metotları yazmayı ZORUNLU kılar (IMPLEMENT)
    /// </summary>
    public class EfProjeDal : EfRepositoryBase<Proje, PortfoyContext>, IProjeDal
    {
        public List<Proje> GetAllByKategoriId(int kategoriId)
        {
            // Base'deki GetAll'ı filtre ile çağırıyoruz: SQL -> WHERE KategoriId = @p0
            return GetAll(p => p.KategoriId == kategoriId);
        }

        public List<ProjeDTO> GetProjeDetaylari(bool sadeceAktifler, int? kategoriId = null)
        {
            // IQueryable: Henüz veritabanına gidilmedi; sorgu adım adım "tarif" ediliyor.
            IQueryable<Proje> sorgu = _dbSet;

            if (sadeceAktifler)
                sorgu = sorgu.Where(p => p.AktifMi && p.Kategori.AktifMi);

            if (kategoriId.HasValue)
                sorgu = sorgu.Where(p => p.KategoriId == kategoriId.Value);

            // select new DTO (projection): SQL'de sadece gereken kolonlar seçilir.
            // p.Kategori.Ad yazınca EF otomatik INNER JOIN üretir. ToList() anında TEK sorgu çalışır.
            return sorgu
                .OrderBy(p => p.SiraNo)
                .Select(p => new ProjeDTO
                {
                    Id = p.Id,
                    Baslik = p.Baslik,
                    Aciklama = p.Aciklama,
                    Teknolojiler = p.Teknolojiler,
                    Rol = p.Rol,
                    Durum = p.Durum,
                    Link = p.Link,
                    SiraNo = p.SiraNo,
                    KategoriId = p.KategoriId,
                    KategoriAdi = p.Kategori.Ad,
                    AktifMi = p.AktifMi
                })
                .ToList();
        }
    }
}
