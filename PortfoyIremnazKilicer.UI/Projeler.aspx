<%@ Page Title="Projeler | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Projeler sayfası. Ana sayfadaki "Projeler" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= PROJELER (Kategoriye göre) ================= --%>
    <section id="projeler" class="section">
        <div class="container">
            <div class="reveal">
                <div class="section-eyebrow">03 // Çalışmalar</div>
                <h2 class="section-title">Projeler &amp; <span class="hi">Katkılar</span></h2>
            </div>

            <%-- Kategori filtresi: Her buton "?kategori=Id" adresine gider; sunucuda
                 ProjeManager.GetirKategoriyeGore(kategoriId) SADECE o kategorinin projelerini getirir. --%>
            <div class="filtre">
                <a class="filtre-dugme <%= SeciliKategoriId == null ? "secili" : "" %>" href="<%= SayfaAdi %>#projeler">Hepsi</a>
                <asp:Repeater ID="rptKategoriler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <a class='filtre-dugme <%# (int)Eval("Id") == SeciliKategoriId ? "secili" : "" %>'
                           href='<%# SayfaAdi %>?kategori=<%# Eval("Id") %>#projeler'><%#: Eval("Ad") %> <small>(<%#: Eval("ProjeSayisi") %>)</small></a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="projects-grid">
                <asp:Repeater ID="rptProjeler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <a class="project-card reveal" <%# LinkOzellikleri(Eval("Link")) %>>
                            <div class="project-id"><span>PROJE_<%# (Container.ItemIndex + 1).ToString("00") %></span><%# DurumHtml(Eval("Durum"), (bool)Eval("LinkVarMi")) %></div>
                            <div class="project-title"><%#: Eval("Baslik") %></div>
                            <%# ParagraflarHtml(Eval("Aciklama"), "project-desc") %>
                            <div class="project-tags">
                                <asp:Repeater ID="rptTeknolojiler" runat="server" DataSource='<%# Eval("TeknolojiListesi") %>'>
                                    <ItemTemplate><span class="ptag <%# EtiketSinifi(Container.DataItem) %>"><%#: Container.DataItem %></span></ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div class="project-link"><%#: AltNot(Eval("Rol"), Eval("Link")) %></div>
                        </a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</div>

</asp:Content>
