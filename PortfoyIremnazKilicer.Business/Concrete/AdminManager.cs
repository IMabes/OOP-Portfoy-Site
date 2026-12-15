using System;
using System.Diagnostics;
using FluentValidation.Results;
using PortfoyIremnazKilicer.Business.Abstract;
using PortfoyIremnazKilicer.Business.Helpers;
using PortfoyIremnazKilicer.Business.ValidationRules;
using PortfoyIremnazKilicer.Core.Abstract;
using PortfoyIremnazKilicer.Core.Concrete;
using PortfoyIremnazKilicer.DataProvider.Abstract;
using PortfoyIremnazKilicer.DataProvider.Concrete.EntityFramework;
using PortfoyIremnazKilicer.DTO.Concrete;
using PortfoyIremnazKilicer.Entity.Concrete;

namespace PortfoyIremnazKilicer.Business.Concrete
{
    public class AdminManager : DisposableBase, IAdminService
    {
        private readonly IAdminDal _adminDal;
        private readonly AdminGirisValidator _validator = new AdminGirisValidator();

        public AdminManager() : this(new EfAdminDal())
        {
        }

        public AdminManager(IAdminDal adminDal)
        {
            _adminDal = adminDal;
        }

        public IslemSonucu<string> GirisYap(AdminGirisDTO dto)
        {
            ValidationResult sonuc = _validator.Validate(dto);
            if (!sonuc.IsValid)
                return IslemSonucu<string>.Hata(Mesajlar.GirisHatali);

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                string kullaniciAdi = dto.KullaniciAdi.Trim();
                AdminKullanici admin = _adminDal.Get(a => a.KullaniciAdi == kullaniciAdi && a.AktifMi);

                // Kullanıcı adı da şifre de yanlış olsa AYNI mesaj: Saldırgan hangi kullanıcı adının var olduğunu öğrenemez.
                if (admin == null || !SifreHasher.Dogrula(dto.Sifre, admin.SifreHash))
                    return IslemSonucu<string>.Hata(Mesajlar.GirisHatali);

                return IslemSonucu<string>.Basari(admin.KullaniciAdi, "Hoş geldiniz.");
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "AdminManager.GirisYap");
                return IslemSonucu<string>.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("AdminManager.GirisYap", sure);
            }
        }

        public IslemSonucu SifreDegistir(string kullaniciAdi, string eskiSifre, string yeniSifre)
        {
            if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < 8)
                return IslemSonucu.Hata("Yeni şifre en az 8 karakter olmalı.");
            if (yeniSifre == eskiSifre)
                return IslemSonucu.Hata("Yeni şifre eskisiyle aynı olamaz.");

            Stopwatch sure = Stopwatch.StartNew();
            try
            {
                AdminKullanici admin = _adminDal.Get(a => a.KullaniciAdi == kullaniciAdi);
                if (admin == null || !SifreHasher.Dogrula(eskiSifre ?? "", admin.SifreHash))
                    return IslemSonucu.Hata("Mevcut şifre hatalı.");

                admin.SifreHash = SifreHasher.Hashle(yeniSifre);
                _adminDal.Update(admin);
                return IslemSonucu.Basari("Şifreniz değiştirildi.");
            }
            catch (Exception ex)
            {
                HataKaydedici.Kaydet(ex, "AdminManager.SifreDegistir");
                return IslemSonucu.Hata(Mesajlar.BeklenmeyenHata);
            }
            finally
            {
                IslemKaydi.Yaz("AdminManager.SifreDegistir", sure);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _adminDal.Dispose();
            base.Dispose(disposing);
        }
    }
}
