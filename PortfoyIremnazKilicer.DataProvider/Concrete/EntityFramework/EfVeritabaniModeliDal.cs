using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.Context;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework
{
    /// <summary>
    /// Veritabanı modelini okur:
    ///  1) SQL Server'ın kendi şema görünümlerinden (INFORMATION_SCHEMA) tablo ve kolonları,
    ///  2) EF'in Code First modelinden .edmx diyagram dosyasını.
    /// Böylece sunumda "veritabanı modeli" hem panelde tablo olarak, hem Visual Studio'da diyagram olarak açılabilir.
    /// </summary>
    public class EfVeritabaniModeliDal : DisposableBase, IVeritabaniModeliDal
    {
        private readonly PortfoyContext _context = new PortfoyContext();

        // SqlQuery<T> sonucunu eşlemek için yardımcı sınıf (kolon adları SQL'deki AS ile aynı).
        public class KolonSatiri
        {
            public string TabloAdi { get; set; }
            public string KolonAdi { get; set; }
            public string VeriTipi { get; set; }
            public int? Uzunluk { get; set; }
            public bool BosOlabilir { get; set; }
            public string Anahtar { get; set; }
        }

        private const string KolonSorgusu = @"
SELECT c.TABLE_NAME AS TabloAdi, c.COLUMN_NAME AS KolonAdi, c.DATA_TYPE AS VeriTipi,
       c.CHARACTER_MAXIMUM_LENGTH AS Uzunluk,
       CAST(CASE WHEN c.IS_NULLABLE = 'YES' THEN 1 ELSE 0 END AS bit) AS BosOlabilir,
       ISNULL((SELECT TOP 1 CASE tc.CONSTRAINT_TYPE WHEN 'PRIMARY KEY' THEN 'PK' ELSE 'FK' END
               FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE k
               JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc ON tc.CONSTRAINT_NAME = k.CONSTRAINT_NAME
               WHERE k.TABLE_NAME = c.TABLE_NAME AND k.COLUMN_NAME = c.COLUMN_NAME
                 AND tc.CONSTRAINT_TYPE IN ('PRIMARY KEY', 'FOREIGN KEY')
               ORDER BY tc.CONSTRAINT_TYPE DESC), '') AS Anahtar
FROM INFORMATION_SCHEMA.COLUMNS c
JOIN INFORMATION_SCHEMA.TABLES t ON t.TABLE_NAME = c.TABLE_NAME AND t.TABLE_TYPE = 'BASE TABLE'
WHERE c.TABLE_NAME <> '__MigrationHistory'
ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION";

        public string VeritabaniAdi()
        {
            return _context.Database.Connection.Database;
        }

        public string SunucuAdi()
        {
            return _context.Database.Connection.DataSource;
        }

        public List<TabloBilgisiDTO> TablolariGetir()
        {
            List<KolonSatiri> satirlar = _context.Database.SqlQuery<KolonSatiri>(KolonSorgusu).ToList();

            List<TabloBilgisiDTO> tablolar = satirlar
                .GroupBy(s => s.TabloAdi)
                .Select(g => new TabloBilgisiDTO
                {
                    TabloAdi = g.Key,
                    Kolonlar = g.Select(s => new KolonBilgisiDTO
                    {
                        KolonAdi = s.KolonAdi,
                        VeriTipi = s.Uzunluk.HasValue
                            ? s.VeriTipi + "(" + (s.Uzunluk.Value == -1 ? "MAX" : s.Uzunluk.Value.ToString()) + ")"
                            : s.VeriTipi,
                        BosOlabilir = s.BosOlabilir,
                        Anahtar = s.Anahtar
                    }).ToList()
                })
                .ToList();

            // Kayıt sayıları. Tablo adları kullanıcıdan değil SQL Server'ın kendi listesinden geldiği
            // için güvenli; yine de köşeli parantez [ ] ile çevreliyoruz.
            foreach (TabloBilgisiDTO tablo in tablolar)
            {
                tablo.KayitSayisi = _context.Database
                    .SqlQuery<int>("SELECT COUNT(*) FROM [" + tablo.TabloAdi.Replace("]", "]]") + "]")
                    .Single();
            }
            return tablolar;
        }

        public string EdmxUret()
        {
            // EdmxWriter: EF6'nın Code First modelini Visual Studio'nun açabildiği .edmx biçimine yazar.
            StringBuilder sb = new StringBuilder();
            using (StringWriter sw = new StringWriter(sb))
            using (XmlWriter xw = XmlWriter.Create(sw, new XmlWriterSettings { Indent = true }))
            {
                EdmxWriter.WriteEdmx(_context, xw);
            }
            return sb.ToString();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
