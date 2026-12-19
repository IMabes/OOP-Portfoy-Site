<%@ Page Title="İremnaz Kılıçer — Siber Güvenlik & Yapay Zeka & IoT" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Tek sayfalık portfolyo (tasarım: www.iremnazkilicer.com). Sayfadaki HER veri Default.aspx.cs'te
    Business katmanındaki servislerden (HakkimdaManager, KategoriManager, ProjeManager, GaleriManager)
    çekilip Literal/Repeater kontrollerine bağlanır (DataBind). Bu sayfa veritabanını hiç tanımaz.

    GÜVENLİK NOTU: <%#: ... %> ve <%: ... %> (iki nokta üst üste ile) yazılan ifadeler HTML-encode edilir.
    Veritabanındaki bir metinde <script> olsa bile çalışmaz, düz yazı olarak görünür (XSS önlemi).
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="uyari uyari-hata sayfa-uyari">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

    <%-- ================= GİRİŞ (HERO) ================= --%>
    <section id="home">
        <div class="corner tl" aria-hidden="true"></div>
        <div class="corner br" aria-hidden="true"></div>
        <div class="container">
            <div class="hero-layout">
                <div class="hero-left">
                    <div class="hero-status"><span class="pulse"></span> FIRSAT ARANIYOR — MANİSA, TÜRKİYE</div>
                    <h1 class="hero-name"><asp:Literal ID="ltlAd" runat="server" Mode="Encode" /><br /><span class="hi"><asp:Literal ID="ltlSoyad" runat="server" Mode="Encode" /></span></h1>
                    <%-- Daktilo efekti: İlk unvan veritabanından gelir (site.js data-ilk'i okur). --%>
                    <p class="hero-roles" id="heroRoles" data-ilk="<%: UnvanMetni %>">// <%: UnvanMetni %></p>
                    <p class="hero-intro"><asp:Literal ID="ltlKisaBio" runat="server" Mode="Encode" /></p>
                    <div class="hero-btns">
                        <a href="Projeler.aspx" class="btn-primary">Çalışmalarımı Gör</a>
                        <a href="Iletisim.aspx" class="btn-ghost">İletişime Geç</a>
                    </div>
                </div>
                <div class="hero-visual">
                    <div class="sphere-wrap">
                        <div class="sphere-ring r1"></div>
                        <div class="sphere-ring r2"></div>
                        <div class="sphere-ring r3"></div>
                        <div class="sphere-center">
                            <div class="sphere-center-text">IK</div>
                            <div class="sphere-center-sub">DEV.SEC.XR</div>
                        </div>
                        <div class="badge-float b5">⛨ SİBER GÜVENLİK</div>
                        <div class="badge-float b3">⬡ XRLAB</div>
                        <div class="badge-float b4">⚡ YAPAY ZEKA</div>
                        <div class="badge-float b1">◈ IoT</div>
                    </div>
                    <div class="hero-terminal">
                        <div class="terminal-bar">
                            <div class="terminal-dot r"></div><div class="terminal-dot y"></div><div class="terminal-dot g"></div>
                        </div>
                        <div class="terminal-line dim">tarama başlatılıyor</div>
                        <div class="terminal-line dim">xrlab: sec_team</div>
                        <div class="terminal-line dim">ai_core: bağlı</div>
                        <div style="color:var(--green); font-family:var(--mono); font-size:10px; margin-top:4px;">✓ hazır<span class="terminal-cursor"></span></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="scroll-hint" aria-hidden="true">KAYDIRIN</div>
    </section>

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

</asp:Content>
