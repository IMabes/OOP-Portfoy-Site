using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    public class AdminKullaniciConfiguration : EntityTypeConfiguration<AdminKullanici>
    {
        public AdminKullaniciConfiguration()
        {
            ToTable("AdminKullanicilar");
            Property(x => x.KullaniciAdi).IsRequired().HasMaxLength(50);

            // SHA-256 hash her zaman 64 karakterlik hex metindir.
            Property(x => x.SifreHash).IsRequired().HasMaxLength(64).IsFixedLength();
        }
    }
}
