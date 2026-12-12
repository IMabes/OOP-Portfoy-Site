<%@ Page Title="Panel" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.PanelAnaSayfa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="ozet-izgara">
        <a class="kart ozet" href="Projeler.aspx"><span><asp:Literal ID="ltlProje" runat="server" /></span>Proje</a>
        <a class="kart ozet" href="Kategoriler.aspx"><span><asp:Literal ID="ltlKategori" runat="server" /></span>Kategori</a>
        <a class="kart ozet" href="Galeri.aspx"><span><asp:Literal ID="ltlGaleri" runat="server" /></span>Galeri kaydı</a>
        <a class="kart ozet" href="Mesajlar.aspx"><span><asp:Literal ID="ltlMesaj" runat="server" /></span>Okunmamış mesaj</a>
    </div>
    <p class="soluk">Soldaki menüden sitedeki tüm içerikleri düzenleyebilirsiniz. "Sitede göster" işareti kaldırılan kayıtlar silinmez, sadece sitede gizlenir.
        Veritabanının tablo ve kolonlarını görmek için <a href="VeritabaniModeli.aspx">Veritabanı Modeli</a> sayfasına bakın.</p>
</asp:Content>
