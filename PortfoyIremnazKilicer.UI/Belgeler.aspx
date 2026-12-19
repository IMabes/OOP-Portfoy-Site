<%@ Page Title="Belgeler | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Belgeler sayfası. Ana sayfadaki "Belgeler" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= BELGELER (Galeri tablosu) ================= --%>
    <section id="belgeler" class="section">
        <div class="container">
            <div class="reveal">
                <div class="section-eyebrow">05 // Belgeler</div>
                <h2 class="section-title">Sertifikalar &amp; <span class="hi">Etkinlikler</span></h2>
            </div>
            <div class="certs-grid">
                <asp:Repeater ID="rptGaleri" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <div class="cert-card reveal">
                            <div class="cert-meta"><%#: BelgeUstBilgi(Eval("Tarih"), Eval("Tur")) %></div>
                            <div class="cert-title"><%#: Eval("Baslik") %></div>
                            <div class="cert-org"><%#: Eval("Aciklama") %></div>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("GorselVarMi") %>'>
                                <div class="cert-actions"><a href="<%#: ResolveUrl("~" + Eval("GorselYolu")) %>" target="_blank" rel="noopener">Belgeyi görüntüle ↗</a></div>
                            </asp:PlaceHolder>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</div>

</asp:Content>
