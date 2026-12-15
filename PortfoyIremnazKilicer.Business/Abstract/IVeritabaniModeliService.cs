using System;
using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IVeritabaniModeliService : IDisposable
    {
        IslemSonucu<List<TabloBilgisiDTO>> TablolariGetir();
        string BaglantiBilgisi();
        IslemSonucu<string> EdmxUret();
    }
}
