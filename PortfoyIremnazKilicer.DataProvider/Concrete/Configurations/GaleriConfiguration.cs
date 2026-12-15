using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    public class GaleriConfiguration : EntityTypeConfiguration<Galeri>
    {
        public GaleriConfiguration()
        {
            ToTable("Galeri");
            Property(x => x.Baslik).IsRequired().HasMaxLength(200);
            Property(x => x.Aciklama).HasMaxLength(500);
            Property(x => x.GorselYolu).HasMaxLength(250);
            Property(x => x.Tur).IsRequired().HasMaxLength(50);
        }
    }
}
