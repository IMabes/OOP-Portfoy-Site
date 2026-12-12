using System;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DTO;

namespace PortfoyIremnazKilicer.Business.Abstract
{
    public interface IAdminService : IDisposable
    {
        IslemSonucu<string> GirisYap(AdminGirisDTO dto);
        IslemSonucu SifreDegistir(string kullaniciAdi, string eskiSifre, string yeniSifre);
    }
}
