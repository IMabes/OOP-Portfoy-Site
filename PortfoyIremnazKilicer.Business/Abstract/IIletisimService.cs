using System;
using System.Collections.Generic;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO.Concrete;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IIletisimService : IDisposable
    {
        IslemSonucu Gonder(IletisimMesajiDTO dto);
        IslemSonucu<List<IletisimMesajiDTO>> GetirTumu();
        IslemSonucu OkunduIsaretle(int id);
        IslemSonucu Sil(int id);
        int OkunmamisSayisi();
    }
}
