<%@ Page Title="İletişim | İremnaz Kılıçer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    İletişim sayfası. Ana sayfadaki "İletişim" bölümünün ayrı sayfa hali.
    Arka plan kodu Default.aspx.cs ile ORTAKTIR (Inherits="...Default"): Bu sayfada olmayan kontrollerin
    alanları null kalır ve yüklenmez; sadece bu bölümün verisi Business katmanından çekilir.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

<div class="ayri-sayfa">
    <%-- ================= İLETİŞİM ================= --%>
    <section id="iletisim" class="section">
        <div class="container">
            <div class="reveal">
                <div class="section-eyebrow">06 // İletişim</div>
                <h2 class="section-title">İletişime <span class="hi">Geç</span></h2>
            </div>
            <div class="contact-grid">
                <div class="reveal">
                    <p class="contact-info-text">
                        Güvenlik, yapay zeka veya IoT projeleri için kararlı bir geliştirici mi arıyorsunuz? Birlikte anlamlı şeyler
                        inşa edelim. Yeni fırsatlara, iş birliklerine ve ilginç projelere her zaman açığım.
                    </p>
                    <div class="contact-links-list">
                        <%-- Linkler HakkimdaDTO'dan (LinkedIn, e-posta, GitHub, Instagram, TryHackMe). Boş olanlar listeye girmez. --%>
                        <asp:Repeater ID="rptBaglantilar" runat="server" EnableViewState="false">
                            <ItemTemplate>
                                <a href="<%#: Eval("Adres") %>" target="_blank" rel="noopener" class="clink">
                                    <span class="clink-icon"><%#: Eval("Ikon") %></span>
                                    <div>
                                        <span class="clink-label"><%#: Eval("Etiket") %></span>
                                        <span class="clink-val"><%#: Eval("Gorunen") %></span>
                                    </div>
                                </a>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="reveal">
                    <div class="contact-form">
                        <%-- Sonuç kutusu: Başarı veya validation (FluentValidation) hataları burada listelenir. --%>
                        <asp:Panel ID="pnlSonuc" runat="server" Visible="false">
                            <strong><asp:Literal ID="ltlSonucMesaj" runat="server" Mode="Encode" /></strong>
                            <ul>
                                <asp:Repeater ID="rptHatalar" runat="server">
                                    <ItemTemplate><li><%#: Container.DataItem %></li></ItemTemplate>
                                </asp:Repeater>
                            </ul>
                        </asp:Panel>

                        <%-- required/maxlength: Tarayıcıda ilk kontrol. ASIL kontrol sunucuda FluentValidation ile yapılır. --%>
                        <div class="form-row">
                            <div class="form-group">
                                <label class="form-label" for="<%= txtAdSoyad.ClientID %>">Ad Soyad</label>
                                <asp:TextBox ID="txtAdSoyad" runat="server" CssClass="form-input" MaxLength="100" placeholder="Adınız Soyadınız" required="required" />
                            </div>
                            <div class="form-group">
                                <label class="form-label" for="<%= txtEmail.ClientID %>">E-posta</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" TextMode="Email" MaxLength="150" placeholder="eposta@adresiniz.com" required="required" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="<%= txtKonu.ClientID %>">Konu</label>
                            <asp:TextBox ID="txtKonu" runat="server" CssClass="form-input" MaxLength="150" placeholder="Mesajınızın konusu" required="required" />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="<%= txtMesaj.ClientID %>">Mesaj</label>
                            <asp:TextBox ID="txtMesaj" runat="server" CssClass="form-textarea" TextMode="MultiLine" MaxLength="2000" placeholder="Projenizden veya teklifinizden bahsedin..." required="required" />
                        </div>

                        <%-- Bal küpü (honeypot): İnsanlar bu alanı görmez; doluysa mesaj bot'tan gelmiştir. --%>
                        <div class="bal-kupu" aria-hidden="true">
                            <asp:TextBox ID="txtWebsite" runat="server" TabIndex="-1" autocomplete="off" />
                        </div>

                        <asp:Button ID="btnGonder" runat="server" Text="Mesaj Gönder" CssClass="btn-primary" OnClick="btnGonder_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>

</div>

</asp:Content>
