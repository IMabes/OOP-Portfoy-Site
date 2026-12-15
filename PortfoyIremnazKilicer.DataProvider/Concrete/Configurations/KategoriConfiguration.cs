using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    public class KategoriConfiguration : EntityTypeConfiguration<Kategori>
    {
        public KategoriConfiguration()
        {
            ToTable("Kategoriler");
            Property(x => x.Ad).IsRequired().HasMaxLength(100);
            Property(x => x.Aciklama).HasMaxLength(300);
        }
    }
}
