using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DTO;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.DataProvider.Concrete.AdoNet
{
    /// <summary>
    /// TEKNOLOJİDEN BAĞIMSIZLIĞIN İSPATI.
    ///
    /// Bu sınıf IProjeDal'ı Entity Framework KULLANMADAN, saf ADO.NET (SqlConnection, SqlCommand,
    /// SqlDataReader) ile uygular. Aynı veritabanına, aynı tabloya bağlanır.
    ///
    /// Business katmanında ProjeManager'ın constructor'ındaki TEK satırı
    ///     : this(new EfProjeDal())      yerine
    ///     : this(new AdoNetProjeDal())
    /// yapmak yeterlidir: Business, UI, DTO ve Entity'de başka hiçbir satır değişmez ve site aynı çalışır.
    /// Çünkü üst katmanlar "EfProjeDal"ı değil, "IProjeDal" interface'ini tanır.
    /// </summary>
    public class AdoNetProjeDal : DisposableBase, IProjeDal
    {
        // Bağlantı cümlesi EF ile aynı yerden (Web.config) okunur.
        private readonly string _baglanti =
            ConfigurationManager.ConnectionStrings["PortfoyContext"].ConnectionString;

        private const string Kolonlar =
            "p.Id, p.Baslik, p.Aciklama, p.Teknolojiler, p.Rol, p.Durum, p.Link, p.SiraNo, " +
            "p.KategoriId, p.OlusturmaTarihi, p.AktifMi";

        // ---------------- Okuma ----------------

        public List<Proje> GetAll(Expression<Func<Proje, bool>> filtre = null)
        {
            List<Proje> liste = Oku("SELECT " + Kolonlar + " FROM Projeler p ORDER BY p.SiraNo");

            // ADO.NET C# ifadesini SQL'e çeviremez; filtre bellekte uygulanır (Compile).
            // EF'te aynı filtre SQL WHERE olurdu: Teknolojiler arasındaki bir performans farkı.
            return filtre == null ? liste : liste.Where(filtre.Compile()).ToList();
        }

        public List<Proje> GetAllByKategoriId(int kategoriId)
        {
            // Parametreli sorgu (@kategoriId): Değer SQL metnine eklenmez -> SQL Injection olmaz.
            return Oku("SELECT " + Kolonlar + " FROM Projeler p WHERE p.KategoriId = @kategoriId ORDER BY p.SiraNo",
                       new SqlParameter("@kategoriId", kategoriId));
        }

        public Proje GetById(int id)
        {
            return Oku("SELECT " + Kolonlar + " FROM Projeler p WHERE p.Id = @id",
                       new SqlParameter("@id", id)).FirstOrDefault();
        }

        public Proje Get(Expression<Func<Proje, bool>> filtre)
        {
            return GetAll(filtre).FirstOrDefault();
        }

        public int Say(Expression<Func<Proje, bool>> filtre)
        {
            return GetAll(filtre).Count;
        }

        public List<ProjeDTO> GetProjeDetaylari(bool sadeceAktifler, int? kategoriId = null)
        {
            string sql = "SELECT p.Id, p.Baslik, p.Aciklama, p.Teknolojiler, p.Rol, p.Durum, p.Link, p.SiraNo, " +
                         "p.KategoriId, k.Ad AS KategoriAdi, p.AktifMi " +
                         "FROM Projeler p INNER JOIN Kategoriler k ON k.Id = p.KategoriId WHERE 1 = 1";
            if (sadeceAktifler)
                sql += " AND p.AktifMi = 1 AND k.AktifMi = 1";
            if (kategoriId.HasValue)
                sql += " AND p.KategoriId = @kategoriId";
            sql += " ORDER BY p.SiraNo";

            List<ProjeDTO> liste = new List<ProjeDTO>();
            using (SqlConnection baglanti = new SqlConnection(_baglanti))
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                if (kategoriId.HasValue)
                    komut.Parameters.AddWithValue("@kategoriId", kategoriId.Value);

                baglanti.Open();
                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new ProjeDTO
                        {
                            Id = (int)dr["Id"],
                            Baslik = dr["Baslik"] as string,
                            Aciklama = dr["Aciklama"] as string,
                            Teknolojiler = dr["Teknolojiler"] as string,
                            Rol = dr["Rol"] as string,
                            Durum = dr["Durum"] as string,
                            Link = dr["Link"] as string,
                            SiraNo = (int)dr["SiraNo"],
                            KategoriId = (int)dr["KategoriId"],
                            KategoriAdi = dr["KategoriAdi"] as string,
                            AktifMi = (bool)dr["AktifMi"]
                        });
                    }
                }
            }
            return liste;
        }

        // ---------------- Yazma (CRUD) ----------------

        public int Add(Proje entity)
        {
            const string sql = "INSERT INTO Projeler (Baslik, Aciklama, Teknolojiler, Rol, Durum, Link, SiraNo, KategoriId, OlusturmaTarihi, AktifMi) " +
                               "VALUES (@Baslik, @Aciklama, @Teknolojiler, @Rol, @Durum, @Link, @SiraNo, @KategoriId, @OlusturmaTarihi, @AktifMi)";
            return Calistir(sql, Parametreler(entity));
        }

        public int Update(Proje entity)
        {
            const string sql = "UPDATE Projeler SET Baslik=@Baslik, Aciklama=@Aciklama, Teknolojiler=@Teknolojiler, Rol=@Rol, " +
                               "Durum=@Durum, Link=@Link, SiraNo=@SiraNo, KategoriId=@KategoriId, AktifMi=@AktifMi WHERE Id=@Id";
            List<SqlParameter> p = Parametreler(entity);
            p.Add(new SqlParameter("@Id", entity.Id));
            return Calistir(sql, p);
        }

        public int Delete(int id)
        {
            return Calistir("DELETE FROM Projeler WHERE Id = @Id", new List<SqlParameter> { new SqlParameter("@Id", id) });
        }

        // ---------------- Yardımcılar ----------------

        private List<Proje> Oku(string sql, params SqlParameter[] parametreler)
        {
            List<Proje> liste = new List<Proje>();

            // using: Bağlantı, komut ve okuyucu iş bitince (hata olsa bile) kapanır -> Dispose.
            using (SqlConnection baglanti = new SqlConnection(_baglanti))
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                baglanti.Open();
                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Proje
                        {
                            Id = (int)dr["Id"],
                            Baslik = dr["Baslik"] as string,
                            Aciklama = dr["Aciklama"] as string,
                            Teknolojiler = dr["Teknolojiler"] as string,
                            Rol = dr["Rol"] as string,
                            Durum = dr["Durum"] as string,
                            Link = dr["Link"] as string,
                            SiraNo = (int)dr["SiraNo"],
                            KategoriId = (int)dr["KategoriId"],
                            OlusturmaTarihi = (DateTime)dr["OlusturmaTarihi"],
                            AktifMi = (bool)dr["AktifMi"]
                        });
                    }
                }
            }
            return liste;
        }

        private int Calistir(string sql, List<SqlParameter> parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(_baglanti))
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler.ToArray());
                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        // null değerler SQL'e DBNull.Value olarak gider.
        private static List<SqlParameter> Parametreler(Proje p)
        {
            return new List<SqlParameter>
            {
                new SqlParameter("@Baslik", p.Baslik),
                new SqlParameter("@Aciklama", p.Aciklama),
                new SqlParameter("@Teknolojiler", (object)p.Teknolojiler ?? DBNull.Value),
                new SqlParameter("@Rol", (object)p.Rol ?? DBNull.Value),
                new SqlParameter("@Durum", (object)p.Durum ?? DBNull.Value),
                new SqlParameter("@Link", (object)p.Link ?? DBNull.Value),
                new SqlParameter("@SiraNo", p.SiraNo),
                new SqlParameter("@KategoriId", p.KategoriId),
                new SqlParameter("@OlusturmaTarihi", p.OlusturmaTarihi),
                new SqlParameter("@AktifMi", p.AktifMi)
            };
        }
    }
}
