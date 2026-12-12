using System;
using System.Web.UI;

namespace PortfoyIremnazKilicer.UI
{
    public partial class Hata : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 500 durum kodu: Arama motorları ve tarayıcı bu sayfanın bir hata sayfası olduğunu bilsin.
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
