using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.Core.DataAccess.Abstract;
using PortfoyIremnazKilicer.Core.Entities;

namespace PortfoyIremnazKilicer.Core.DataAccess.Concrete.EntityFramework
{
    /// <summary>
    /// REPOSITORY DESIGN PATTERN'in Entity Framework ile yazılmış ortak gövdesi.
    ///
    /// - abstract: Tek başına "new" yapılamaz; EfProjeDal gibi sınıflar bundan türeyip CRUD kodunu tekrar yazmaz.
    /// - DisposableBase'den miras: DISPOSE DESIGN PATTERN (DbContext'i kapatır).
    /// - IEntityRepository&lt;T&gt;'yi implement eder: sözleşmenin EF ile yazılmış hali.
    /// - Generic iki tip alır: T = tablo sınıfı (Proje), TContext = DbContext (PortfoyContext).
    ///   Böylece Core hiçbir projeye özel sınıfı tanımaz; her proje kendi Context'ini verir.
    /// </summary>
    public abstract class EfRepositoryBase<T, TContext> : DisposableBase, IEntityRepository<T>
        where T : BaseEntity
        where TContext : DbContext, new()
    {
        // protected: Alt sınıflar (EfProjeDal) özel sorgu yazabilsin. readonly: Sonradan değiştirilemez.
        protected readonly TContext _context;
        protected readonly DbSet<T> _dbSet;

        /// <summary>
        /// CONSTRUCTOR (ctor): Nesne "new" ile oluşturulduğu anda BİR KEZ çalışan metot.
        /// Burada veritabanı bağlantısını (DbContext) açıyor ve ilgili tabloyu (DbSet) seçiyoruz.
        /// protected: Sadece alt sınıflar (EfProjeDal vb.) çağırabilir.
        /// </summary>
        protected EfRepositoryBase()
        {
            _context = new TContext();   // new() kısıtı sayesinde: EfProjeDal için TContext = PortfoyContext
            _dbSet = _context.Set<T>();
        }

        public List<T> GetAll(Expression<Func<T, bool>> filtre = null)
        {
            // AsNoTracking: Sadece okuyacağımız kayıtlar için EF'in değişiklik takibini kapatıyoruz
            // (daha az bellek, daha hızlı sorgu).
            // filtre null değilse Where SQL'e "WHERE ..." olarak eklenir; tablo belleğe çekilip süzülmez.
            return filtre == null
                ? _dbSet.AsNoTracking().ToList()
                : _dbSet.AsNoTracking().Where(filtre).ToList();
        }

        public T GetById(int id)
        {
            // Find: Önce context'in belleğine bakar, yoksa veritabanına gider. Takip edilir (Update için).
            return _dbSet.Find(id);
        }

        public T Get(Expression<Func<T, bool>> filtre)
        {
            return _dbSet.FirstOrDefault(filtre);
        }

        public int Say(Expression<Func<T, bool>> filtre)
        {
            // SELECT COUNT(*) ... WHERE ... : Sadece tek bir sayı döner, satırlar belleğe gelmez.
            return _dbSet.Count(filtre);
        }

        public int Add(T entity)
        {
            _dbSet.Add(entity);
            return Kaydet(entity);
        }

        public int Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            return Kaydet(entity);
        }

        public int Delete(int id)
        {
            T entity = _dbSet.Find(id);
            if (entity == null)
                return 0;

            _dbSet.Remove(entity);
            return Kaydet(entity);
        }

        /// <summary>
        /// SaveChanges hata verirse nesneyi context'ten ayırır (Detached) ve hatayı yukarı fırlatır (throw).
        /// Neden? Context bu sınıfın ömrü boyunca açık; hatalı nesne içinde kalırsa sonraki
        /// her SaveChanges aynı hatayı tekrar verirdi. Hatayı ise Business katmanı yakalar.
        /// </summary>
        private int Kaydet(T entity)
        {
            try
            {
                return _context.SaveChanges();
            }
            catch
            {
                _context.Entry(entity).State = EntityState.Detached;
                throw;
            }
        }

        /// <summary>
        /// Dispose pattern'in alt sınıf tarafı: DbContext'i (veritabanı bağlantısını) kapatır,
        /// sonra zinciri base.Dispose ile DisposableBase'e iletir.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
