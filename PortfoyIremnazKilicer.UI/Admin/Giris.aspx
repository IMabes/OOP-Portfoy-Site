<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Giris.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.Giris" %>
<%-- Giriş sayfası Admin.Master'ı KULLANMAZ: Master, giriş yapılmış kullanıcı için tasarlandı. --%>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Yönetim Paneli Girişi</title>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@400;600&display=swap" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" runat="server" />
    <link href="~/Content/admin.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server" class="giris-sayfasi">
        <div class="kart giris-kart">
            <p class="etiket">// yönetim paneli</p>
            <h1>Giriş Yap</h1>

            <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="uyari uyari-hata">
                <asp:Literal ID="ltlHata" runat="server" Mode="Encode" />
            </asp:Panel>

            <label for="<%= txtKullaniciAdi.ClientID %>">Kullanıcı adı</label>
            <asp:TextBox ID="txtKullaniciAdi" runat="server" MaxLength="50" required="required" autocomplete="username" />

            <label for="<%= txtSifre.ClientID %>">Şifre</label>
            <asp:TextBox ID="txtSifre" runat="server" TextMode="Password" MaxLength="100" required="required" autocomplete="current-password" />

            <asp:Button ID="btnGiris" runat="server" Text="Giriş" CssClass="buton" OnClick="btnGiris_Click" />
            <a class="soluk" href="../Default.aspx">&larr; Siteye dön</a>
        </div>
    </form>
</body>
</html>
