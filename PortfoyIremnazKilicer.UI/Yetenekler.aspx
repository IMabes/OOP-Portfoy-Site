<%@ Page Title="Yetenekler | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Yetenekler sayfası. Ana sayfadaki "Yetenekler" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= YETENEKLER (iç içe Repeater) ================= --%>
    <section id="yetenekler" class="section">
        <div class="container">
            <div class="reveal">
                <div class="section-eyebrow">02 // Yetenekler</div>
                <h2 class="section-title">Yetenek <span class="hi">Matrisi</span></h2>
            </div>
            <div class="skills-grid">
                <%-- Veri: HakkimdaDTO.YetenekGruplari ("Başlık: etiket, etiket" satırlarını Business listeye çevirdi). --%>
                <asp:Repeater ID="rptYetenekGruplari" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <div class="skill-card reveal">
                            <span class="skill-cat-icon"><%# YetenekIkonu(Container.ItemIndex) %></span>
                            <div class="skill-cat-title"><%#: Eval("Baslik") %></div>
                            <div class="skill-tags">
                                <asp:Repeater ID="rptEtiketler" runat="server" DataSource='<%# Eval("Etiketler") %>'>
                                    <ItemTemplate><span class="stag <%# YetenekRengi(((RepeaterItem)Container.Parent.Parent).ItemIndex) %>"><%#: Container.DataItem %></span></ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</div>

</asp:Content>
