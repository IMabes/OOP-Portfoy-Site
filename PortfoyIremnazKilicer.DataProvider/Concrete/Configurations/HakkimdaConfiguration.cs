using System.Data.Entity.ModelConfiguration;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.Configurations
{
    /// <summary>
    /// Fluent API: Tablo ayarlarını Entity sınıfına attribute yazmadan, kodla yaparız.
    /// Böylece Entity katmanı EF'ten bağımsız kalır.
    /// HasMaxLength olmadan EF metinleri nvarchar(MAX) yapar; IsRequired kolonu NOT NULL yapar.
    /// </summary>
    public class HakkimdaConfiguration : EntityTypeConfiguration<Hakkimda>
    {
        public HakkimdaConfiguration()
        {
            ToTable("Hakkimda");
            Property(x => x.AdSoyad).IsRequired().HasMaxLength(100);
            Property(x => x.Unvan).HasMaxLength(150);
            Property(x => x.KisaBio).HasMaxLength(600);
            Property(x => x.Detay).HasMaxLength(4000);
            Property(x => x.Okul).HasMaxLength(150);
            Property(x => x.Bolum).HasMaxLength(150);
            Property(x => x.Sinif).HasMaxLength(50);
            Property(x => x.Gno).HasPrecision(3, 2);
            Property(x => x.Sehir).HasMaxLength(50);
            Property(x => x.Email).IsRequired().HasMaxLength(150);
            Property(x => x.FotografYolu).HasMaxLength(250);
            Property(x => x.Yetenekler).HasMaxLength(2000);
            Property(x => x.Deneyimler).HasMaxLength(3000);
            Property(x => x.GithubUrl).HasMaxLength(250);
            Property(x => x.LinkedinUrl).HasMaxLength(250);
            Property(x => x.InstagramUrl).HasMaxLength(250);
            Property(x => x.TryHackMeUrl).HasMaxLength(250);
        }
    }
}
