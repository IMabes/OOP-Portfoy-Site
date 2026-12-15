using System.Collections.Generic;
using System.IO;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IGaleriService : ICrudService<GaleriDTO>
    {
        IslemSonucu<List<GaleriDTO>> GetirTumu(bool sadeceAktifler);

        // Yüklenen görseli kontrol edip (uzantı, boyut) diske kaydeder; site içi yolunu döner.
        IslemSonucu<string> GorselKaydet(Stream icerik, string dosyaAdi, int boyutByte, string klasorFizikselYol);
    }
}
