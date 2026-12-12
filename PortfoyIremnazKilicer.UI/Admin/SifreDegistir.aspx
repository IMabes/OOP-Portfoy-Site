<%@ Page Title="Şifre Değiştir" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="SifreDegistir.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.SifreDegistir" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="kart admin-form" style="max-width: 420px;">
        <label>Mevcut şifre</label>
        <asp:TextBox ID="txtEskiSifre" runat="server" TextMode="Password" autocomplete="current-password" />
        <label>Yeni şifre (en az 8 karakter)</label>
        <asp:TextBox ID="txtYeniSifre" runat="server" TextMode="Password" autocomplete="new-password" />
        <label>Yeni şifre (tekrar)</label>
        <asp:TextBox ID="txtYeniSifreTekrar" runat="server" TextMode="Password" autocomplete="new-password" />
        <div class="form-butonlar">
            <asp:Button ID="btnDegistir" runat="server" Text="Şifreyi Değiştir" CssClass="buton" OnClick="btnDegistir_Click" />
        </div>
    </div>
</asp:Content>
