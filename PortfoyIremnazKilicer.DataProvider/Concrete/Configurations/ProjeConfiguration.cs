using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    public class ProjeConfiguration : EntityTypeConfiguration<Proje>
    {
        public ProjeConfiguration()
        {
            ToTable("Projeler");
            Property(x => x.Baslik).IsRequired().HasMaxLength(150);
            Property(x => x.Aciklama).IsRequired().HasMaxLength(1000);
            Property(x => x.Teknolojiler).HasMaxLength(300);
            Property(x => x.Rol).HasMaxLength(150);
            Property(x => x.Durum).HasMaxLength(50);
            Property(x => x.Link).HasMaxLength(250);

            // İlişki: Her projenin zorunlu olarak bir kategorisi var (HasRequired),
            // bir kategorinin birçok projesi var (WithMany). Foreign key: KategoriId.
            // WillCascadeOnDelete(false): Kategori silinince projeler sessizce silinmesin.
            HasRequired(x => x.Kategori)
                .WithMany(k => k.Projeler)
                .HasForeignKey(x => x.KategoriId)
                .WillCascadeOnDelete(false);
        }
    }
}
