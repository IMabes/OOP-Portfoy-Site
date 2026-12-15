using System.Data.Entity;
using PortfoyIremnazKilicer.DataProvider.Concrete.Configurations;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Context
{
    /// <summary>
    /// DbContext: Entity Framework'ün SQL Server ile köprüsü.
    ///
    /// CODE FIRST: Tabloları SQL ile biz yazmıyoruz. EF, Entity sınıflarına ve aşağıdaki
    /// DbSet'lere bakarak veritabanını ve tabloları KENDİSİ oluşturur.
    /// MIGRATION KULLANILMIYOR: Veritabanı, ilk bağlantıda PortfoyInitializer ile oluşturulur.
    /// </summary>
    public class PortfoyContext : DbContext
    {
        // static constructor: Uygulama ömründe BİR KEZ çalışır; veritabanı başlatıcısını tanıtır.
        static PortfoyContext()
        {
            Database.SetInitializer(new PortfoyInitializer());
        }

        // "name=PortfoyContext": SQL Server bağlantı cümlesi UI projesindeki Web.config'ten okunur.
        // base(...) : Üst sınıfın (DbContext) constructor'ını bu parametreyle çağırır.
        public PortfoyContext() : base("name=PortfoyContext")
        {
        }

        // Her DbSet = SQL Server'da bir tablo.
        public DbSet<Hakkimda> Hakkimda { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Proje> Projeler { get; set; }
        public DbSet<Galeri> Galeri { get; set; }
        public DbSet<IletisimMesaji> IletisimMesajlari { get; set; }
        public DbSet<AdminKullanici> AdminKullanicilar { get; set; }

        // Kolon uzunlukları, zorunlu alanlar ve ilişkiler Fluent API ile burada yüklenir.
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new HakkimdaConfiguration());
            modelBuilder.Configurations.Add(new KategoriConfiguration());
            modelBuilder.Configurations.Add(new ProjeConfiguration());
            modelBuilder.Configurations.Add(new GaleriConfiguration());
            modelBuilder.Configurations.Add(new IletisimMesajiConfiguration());
            modelBuilder.Configurations.Add(new AdminKullaniciConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
