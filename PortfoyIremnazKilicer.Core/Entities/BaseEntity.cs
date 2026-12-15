using System;

namespace PortfoyIremnazKilicer.Core.Entities
{
    /// <summary>
    /// Tüm tablolarda ortak olan kolonları tek yerde toplayan soyut (abstract) sınıf.
    /// abstract olduğu için "new BaseEntity()" yazılamaz; sadece miras alınır.
    /// Örnek: public class Proje : BaseEntity { ... }
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        // Birincil anahtar (Primary Key). EF, "Id" adını görünce bunu otomatik PK yapar.
        public int Id { get; set; }

        // Kaydın ne zaman eklendiği. Varsayılan değer: nesne oluşturulduğu an.
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Kaydı silmek yerine pasif yapabilmek için (soft delete).
        // Sitede sadece AktifMi = true olanlar gösterilir.
        public bool AktifMi { get; set; } = true;
    }
}
