<%@ Page Title="Hakkımda | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Hakkımda sayfası. Ana sayfadaki "Hakkımda" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= HAKKIMDA ================= --%>
    <section id="hakkimda" class="section">
        <div class="container">
            <div class="about-grid">
                <div class="reveal">
                    <div class="id-card">
                        <div class="id-photo">
                            <asp:Panel ID="pnlBasHarf" runat="server" CssClass="id-photo-initials">
                                <asp:Literal ID="ltlBasHarfler" runat="server" Mode="Encode" />
                            </asp:Panel>
                            <asp:Panel ID="pnlFoto" runat="server" CssClass="id-photo-overlay" Visible="false">
                                <asp:Image ID="imgProfil" runat="server" AlternateText="Profil fotoğrafı" />
                            </asp:Panel>
                        </div>
                        <div class="id-field"><div class="id-label">Ad Soyad</div><div class="id-value"><asp:Literal ID="ltlAdSoyad" runat="server" Mode="Encode" /></div></div>
                        <div class="id-field"><div class="id-label">Üniversite</div><div class="id-value"><asp:Literal ID="ltlOkul" runat="server" Mode="Encode" /></div></div>
                        <div class="id-field"><div class="id-label">Bölüm</div><div class="id-value"><asp:Literal ID="ltlBolum" runat="server" Mode="Encode" /></div></div>
                        <div class="id-field"><div class="id-label">Ekip</div><div class="id-value"><asp:Literal ID="ltlUnvan" runat="server" Mode="Encode" /></div></div>
                        <div class="id-field"><div class="id-label">Konum</div><div class="id-value"><asp:Literal ID="ltlSehir" runat="server" Mode="Encode" /></div></div>
                        <div class="id-field"><div class="id-label">E-posta</div><div class="id-value mono"><asp:Literal ID="ltlEmail" runat="server" Mode="Encode" /></div></div>
                        <div class="id-stats">
                            <div class="id-stat"><div class="id-stat-num"><asp:Literal ID="ltlProjeSayisi" runat="server" /></div><div class="id-stat-lbl">PROJE</div></div>
                            <div class="id-stat"><div class="id-stat-num">%8</div><div class="id-stat-lbl">THM GLOBAL</div></div>
                            <div class="id-stat"><div class="id-stat-num"><asp:Literal ID="ltlGno" runat="server" Mode="Encode" /></div><div class="id-stat-lbl">GNO</div></div>
                        </div>
                    </div>
                </div>
                <div class="about-text reveal">
                    <div class="section-eyebrow">01 // Hakkımda</div>
                    <h2 class="section-title">Siber Güvenlik &amp;<br /><span class="hi">Ağ Güvenliği</span></h2>
                    <%-- Detay metni Default.aspx.cs'te ENCODE edilip paragraflara bölünür (PassThrough güvenlidir). --%>
                    <asp:Literal ID="ltlDetay" runat="server" Mode="PassThrough" />
                </div>
            </div>
        </div>
    </section>

</div>

</asp:Content>
