using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IKategoriService : ICrudService<KategoriDTO>
    {
        IslemSonucu<List<KategoriDTO>> GetirTumu(bool sadeceAktifler);
    }
}
