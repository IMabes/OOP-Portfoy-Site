using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Core.DataAccess.Abstract
{
    /// <summary>
    /// Repository Design Pattern'in GENEL sözleşmesi (interface).
    /// Tüm tabloların ortak CRUD işlemlerini tanımlar: NE yapılacağını söyler, NASIL yapılacağını söylemez.
    /// "Nasıl" kısmını DataProvider katmanındaki sınıflar yazar (Entity Framework ile: EfRepositoryBase ve EfProjeDal).
    ///
    /// where T : class, IEntity  -> T sadece bir tablo sınıfı olabilir.
    /// : IDisposable             -> Dal nesneleri using bloğuyla kapatılabilir (Dispose Design Pattern).
    ///
    /// Bu interface hiçbir teknolojiye (EF, SQL) bağlı DEĞİLDİR: Core projesinin hiçbir paket referansı yoktur.
    /// </summary>
    public interface IEntityRepository<T> : IDisposable where T : class, IEntity
    {
        // filtre verilmezse (null) tüm kayıtlar, verilirse şarta uyanlar gelir.  Örn: GetAll(p => p.AktifMi)
        List<T> GetAll(Expression<Func<T, bool>> filtre = null);

        // Id'ye göre tek kayıt. Bulamazsa null.
        T GetById(int id);

        // Şarta uyan ilk kayıt. Bulamazsa null.
        T Get(Expression<Func<T, bool>> filtre);

        // Şarta uyan kayıt sayısı (SQL'de COUNT olarak çalışır).
        int Say(Expression<Func<T, bool>> filtre);

        // CRUD: Create / Update / Delete. Geriye etkilenen satır sayısı döner.
        int Add(T entity);
        int Update(T entity);
        int Delete(int id);
    }
}
