using System;

namespace PortfoyIremnazKilicer.Core.Abstract
{
    /// <summary>
    /// Dispose Design Pattern'in standart (Microsoft önerisi) uygulaması.
    ///
    /// Neden lazım? Repository'ler içinde DbContext (veritabanı bağlantısı) tutulur.
    /// Bağlantı işi bitince kapatılmazsa SQL Server'da açık bağlantı birikir.
    /// Bu sınıfı miras alan her sınıf "using (...) { }" bloğunda kullanılabilir
    /// ve blok bitince Dispose() otomatik çağrılır.
    ///
    /// abstract: Tek başına bir anlamı yok, sadece miras alınmak için var.
    /// </summary>
    public abstract class DisposableBase : IDisposable
    {
        // Dispose iki kez çağrılırsa ikinci seferde hiçbir şey yapmamak için bayrak.
        private bool _disposed = false;

        // Dışarıdan çağrılan metot. (using bloğu bitince .NET bunu çağırır.)
        public void Dispose()
        {
            Dispose(true);

            // Temizliği biz yaptık; Garbage Collector'ın tekrar uğraşmasına gerek yok.
            GC.SuppressFinalize(this);
        }

        // Asıl temizlik burada. protected virtual: alt sınıflar ezip (override) kendi
        // kaynaklarını (ör. DbContext) kapatır, sonra base.Dispose(disposing) çağırır.
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // Yönetilen kaynaklar alt sınıflarda temizlenir.
            }

            _disposed = true;
        }
    }
}
