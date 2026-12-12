namespace PortfoyIremnazKilicer.Core.Abstract
{
    /// <summary>
    /// Veritabanındaki her tabloyu temsil eden sınıfın uyması gereken sözleşme.
    /// "Bu sınıf bir tablodur ve bir Id'si vardır" demenin yoludur.
    /// Generic repository, sadece IEntity olan tiplerle çalışacak şekilde kısıtlanır.
    /// </summary>
    public interface IEntity
    {
        int Id { get; set; }
    }
}
