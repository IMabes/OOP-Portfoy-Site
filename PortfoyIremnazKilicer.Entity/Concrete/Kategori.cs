using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Abstract;

namespace PortfoyIremnazKilicer.Entity.Concrete
{
    /// <summary>
    /// TABLO 2: Kategoriler — Proje kategorileri ("Siber Güvenlik", "IoT ve Donanım" ...).
    /// Tahtadaki "Projeler -> Kategoriler" ilişkisi: Bir kategoride birçok proje olur (Bire-Çok, 1-N).
    /// </summary>
    public class Kategori : BaseEntity
    {
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public int SiraNo { get; set; }

        // Navigation property: Bu kategorideki projeler.
        // virtual -> EF ilişkili veriyi gerektiğinde kendisi yükleyebilsin (lazy loading).
        public virtual ICollection<Proje> Projeler { get; set; }

        public Kategori()
        {
            // Liste hiç null olmasın (NullReferenceException önlemi).
            Projeler = new HashSet<Proje>();
        }
    }
}
