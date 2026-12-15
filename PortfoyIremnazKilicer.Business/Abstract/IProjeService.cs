using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IProjeService : ICrudService<ProjeDTO>
    {
        // sadeceAktifler: true -> site (gizliler görünmez), false -> yönetim paneli (hepsi).
        IslemSonucu<List<ProjeDTO>> GetirTumu(bool sadeceAktifler);

        // Kategori Id'sine göre projeler (sitedeki ve paneldeki kategori filtresi).
        IslemSonucu<List<ProjeDTO>> GetirKategoriyeGore(int kategoriId, bool sadeceAktifler);
    }
}
