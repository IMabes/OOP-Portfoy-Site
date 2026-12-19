<%@ Page Title="Deneyim | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Deneyim sayfası. Ana sayfadaki "Deneyim" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= DENEYİM ================= --%>
    <section id="deneyim" class="section">
        <div class="container">
            <div class="reveal">
                <div class="section-eyebrow">04 // Deneyim</div>
                <h2 class="section-title">Deneyim &amp; <span class="hi">Topluluklar</span></h2>
            </div>
            <div class="timeline">
                <div class="timeline-line"></div>
                <%-- Veri: HakkimdaDTO.DeneyimListesi ("Tarih | Pozisyon | Kurum | Tür | Açıklama" satırlarından). --%>
                <asp:Repeater ID="rptDeneyimler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <div class="tl-item reveal">
                            <div class="tl-dot"></div>
                            <div class="tl-date"><%#: Eval("Tarih") %></div>
                            <div class="tl-role"><%#: Eval("Pozisyon") %></div>
                            <div class="tl-org">@ <%#: Eval("Kurum") %></div>
                            <span class="tl-type <%# TurSinifi(Eval("Tur")) %>" style='<%# string.IsNullOrEmpty((string)Eval("Tur")) ? "display:none" : "" %>'><%#: Eval("Tur") %></span>
                            <div class="tl-body"><%#: Eval("Aciklama") %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</div>

</asp:Content>
