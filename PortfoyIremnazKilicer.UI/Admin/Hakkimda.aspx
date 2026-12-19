<%@ Page Title="Hakkımda" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Hakkimda.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.Hakkimda" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="kart admin-form">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="iki-sutun">
            <div><label>Ad Soyad</label><asp:TextBox ID="txtAdSoyad" runat="server" MaxLength="100" /></div>
            <div><label>E-posta</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" /></div>
        </div>

        <label>Unvan</label>
        <asp:TextBox ID="txtUnvan" runat="server" MaxLength="150" />

        <label>Kısa tanıtım (ana sayfadaki tek cümle)</label>
        <asp:TextBox ID="txtKisaBio" runat="server" MaxLength="600" />

        <label>Hakkımda metni</label>
        <asp:TextBox ID="txtDetay" runat="server" TextMode="MultiLine" Rows="6" MaxLength="4000" />

        <div class="iki-sutun">
            <div><label>Okul</label><asp:TextBox ID="txtOkul" runat="server" MaxLength="150" /></div>
            <div><label>Bölüm</label><asp:TextBox ID="txtBolum" runat="server" MaxLength="150" /></div>
            <div><label>Sınıf</label><asp:TextBox ID="txtSinif" runat="server" MaxLength="50" /></div>
            <div><label>GNO (örn. 3,45)</label><asp:TextBox ID="txtGno" runat="server" MaxLength="4" /></div>
            <div><label>Şehir</label><asp:TextBox ID="txtSehir" runat="server" MaxLength="50" /></div>
            <div><label>Fotoğraf yolu (örn. /Content/img/profil.jpg)</label><asp:TextBox ID="txtFotograf" runat="server" MaxLength="250" /></div>
        </div>

        <label>Yetenekler — her satır bir grup: <code>Başlık: etiket, etiket, ...</code></label>
        <asp:TextBox ID="txtYetenekler" runat="server" TextMode="MultiLine" Rows="7" MaxLength="2000" CssClass="mono" />

        <label>Deneyimler — her satır: <code>Tarih | Pozisyon | Kurum | Tür | Açıklama</code> (son ikisi isteğe bağlı)</label>
        <asp:TextBox ID="txtDeneyimler" runat="server" TextMode="MultiLine" Rows="9" MaxLength="3000" CssClass="mono" />

        <div class="iki-sutun">
            <div><label>GitHub</label><asp:TextBox ID="txtGithub" runat="server" MaxLength="250" /></div>
            <div><label>LinkedIn</label><asp:TextBox ID="txtLinkedin" runat="server" MaxLength="250" /></div>
            <div><label>Instagram</label><asp:TextBox ID="txtInstagram" runat="server" MaxLength="250" /></div>
            <div><label>TryHackMe</label><asp:TextBox ID="txtTryHackMe" runat="server" MaxLength="250" /></div>
        </div>

        <div class="form-butonlar">
            <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="buton" OnClick="btnKaydet_Click" />
        </div>
    </div>
</asp:Content>
