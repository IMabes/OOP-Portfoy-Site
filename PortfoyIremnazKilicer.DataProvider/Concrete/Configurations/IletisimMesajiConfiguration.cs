using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    public class IletisimMesajiConfiguration : EntityTypeConfiguration<IletisimMesaji>
    {
        public IletisimMesajiConfiguration()
        {
            ToTable("IletisimMesajlari");
            Property(x => x.AdSoyad).IsRequired().HasMaxLength(100);
            Property(x => x.Email).IsRequired().HasMaxLength(150);
            Property(x => x.Konu).IsRequired().HasMaxLength(150);
            Property(x => x.Mesaj).IsRequired().HasMaxLength(2000);
        }
    }
}
