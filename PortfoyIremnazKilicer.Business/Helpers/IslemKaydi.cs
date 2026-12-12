using System.Diagnostics;

namespace PortfoyIremnazKilicer.Business.Helpers
{
    /// <summary>
    /// Her servis metodunun "finally" bloğunda çağrılır: İşlemin kaç milisaniye sürdüğünü kaydeder.
    /// finally, işlem başarılı da olsa hata da verse çalıştığı için süre HER durumda ölçülür.
    /// Visual Studio'da Output penceresinde görünür. Yavaş çalışan sorguları bulmak (optimizasyon) için kullanılır.
    /// </summary>
    public static class IslemKaydi
    {
        public static void Yaz(string islem, Stopwatch sure)
        {
            sure.Stop();
            Trace.WriteLine(islem + " -> " + sure.ElapsedMilliseconds + " ms");
        }
    }
}
