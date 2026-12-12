<%@ Page Title="İremnaz Kılıçer | Portfolyo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Default" MaintainScrollPositionOnPostback="true" %>
<%--
    Tek sayfalık portfolyo. Sayfadaki HER veri Default.aspx.cs'te Business katmanındaki
    servislerden (HakkimdaManager, KategoriManager, ProjeManager, GaleriManager) çekilip
    Repeater kontrollerine bağlanır (DataBind). Bu sayfa veritabanını hiç tanımaz.

    GÜVENLİK NOTU: <%#: ... %> (iki nokta üst üste ile) yazılan ifadeler HTML-encode edilir.
    Veritabanındaki bir metinde <script> olsa bile çalışmaz, düz yazı olarak görünür (XSS önlemi).
    Literal kontrollerinde de aynı iş için Mode="Encode" kullanıldı.
--%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlYuklemeHatasi" runat="server" Visible="false" CssClass="kapsayici uyari uyari-hata">
        <asp:Literal ID="ltlYuklemeHatasi" runat="server" Mode="Encode" />
    </asp:Panel>

    <%-- ================= GİRİŞ (HERO) ================= --%>
    <section id="ana-sayfa" class="hero">
        <div class="kapsayici hero-ic">
            <div class="hero-metin">
                <p class="etiket">// merhaba, ben</p>
                <h1><asp:Literal ID="ltlAdSoyad" runat="server" Mode="Encode" /></h1>
                <p class="unvan"><asp:Literal ID="ltlUnvan" runat="server" Mode="Encode" /></p>
                <p class="kisa-bio"><asp:Literal ID="ltlKisaBio" runat="server" Mode="Encode" /></p>
                <div class="hero-butonlar">
                    <a href="#projeler" class="buton">Projelerimi Gör</a>
                    <a href="#iletisim" class="buton buton-cizgi">Bana Yaz</a>
                </div>
            </div>
            <div class="hero-gorsel">
                <asp:Image ID="imgProfil" runat="server" CssClass="profil-foto" Visible="false" AlternateText="Profil fotoğrafı" />
                <asp:Panel ID="pnlBasHarf" runat="server" CssClass="profil-harf">
                    <asp:Literal ID="ltlBasHarfler" runat="server" Mode="Encode" />
                </asp:Panel>
            </div>
        </div>
    </section>

    <%-- ================= HAKKIMDA ================= --%>
    <section id="hakkimda" class="bolum">
        <div class="kapsayici">
            <h2 class="bolum-baslik"><span>01.</span> Hakkımda</h2>
            <div class="hakkimda-izgara">
                <p class="hakkimda-metin"><asp:Literal ID="ltlDetay" runat="server" Mode="PassThrough" /></p>
                <ul class="bilgi-listesi">
                    <li><span>Okul</span><asp:Literal ID="ltlOkul" runat="server" Mode="Encode" /></li>
                    <li><span>Bölüm</span><asp:Literal ID="ltlBolum" runat="server" Mode="Encode" /></li>
                    <li><span>Sınıf</span><asp:Literal ID="ltlSinif" runat="server" Mode="Encode" /></li>
                    <li><span>GNO</span><asp:Literal ID="ltlGno" runat="server" Mode="Encode" /></li>
                    <li><span>Şehir</span><asp:Literal ID="ltlSehir" runat="server" Mode="Encode" /></li>
                </ul>
            </div>
        </div>
    </section>

    <%-- ================= YETENEKLER (iç içe Repeater) ================= --%>
    <section id="yetenekler" class="bolum bolum-koyu">
        <div class="kapsayici">
            <h2 class="bolum-baslik"><span>02.</span> Yetenekler</h2>
            <div class="yetenek-izgara">
                <%-- Veri: HakkimdaDTO.YetenekGruplari. Veritabanında düz metin olan "Güvenlik: CTF, OSINT"
                     satırlarını Business katmanı bu listeye çevirdi. EnableViewState=false: Sayfa hafif kalsın. --%>
                <asp:Repeater ID="rptYetenekGruplari" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <div class="kart">
                            <h3><%#: Eval("Baslik") %></h3>
                            <div class="etiketler">
                                <asp:Repeater ID="rptEtiketler" runat="server" DataSource='<%# Eval("Etiketler") %>'>
                                    <ItemTemplate>
                                        <span class="rozet"><%#: Container.DataItem %></span>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <%-- ================= PROJELER (Kategoriye göre) ================= --%>
    <section id="projeler" class="bolum">
        <div class="kapsayici">
            <h2 class="bolum-baslik"><span>03.</span> Projeler</h2>

            <%-- Kategori filtresi: Her buton "?kategori=Id" adresine gider. Sunucuda
                 ProjeManager.GetirKategoriyeGore(kategoriId) -> EfProjeDal.GetProjeDetaylari(..., kategoriId)
                 çalışır ve SADECE o kategorinin projeleri veritabanından çekilir. --%>
            <div class="filtre">
                <a class="filtre-dugme <%= SeciliKategoriId == null ? "secili" : "" %>" href="Default.aspx#projeler">Hepsi</a>
                <asp:Repeater ID="rptKategoriler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <a class='filtre-dugme <%# (int)Eval("Id") == SeciliKategoriId ? "secili" : "" %>'
                           href='Default.aspx?kategori=<%# Eval("Id") %>#projeler'><%#: Eval("Ad") %> <small>(<%#: Eval("ProjeSayisi") %>)</small></a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="proje-izgara">
                <asp:Repeater ID="rptProjeler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <article class="kart proje-kart">
                            <div class="proje-ust">
                                <span class="proje-kategori"><%#: Eval("KategoriAdi") %></span>
                                <span class="proje-durum"><%#: Eval("Durum") %></span>
                            </div>
                            <h3><%#: Eval("Baslik") %></h3>
                            <p><%#: Eval("Aciklama") %></p>
                            <p class="proje-rol"><%#: Eval("Rol") %></p>
                            <div class="etiketler">
                                <asp:Repeater ID="rptTeknolojiler" runat="server" DataSource='<%# Eval("TeknolojiListesi") %>'>
                                    <ItemTemplate>
                                        <span class="rozet rozet-kucuk"><%#: Container.DataItem %></span>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <asp:PlaceHolder ID="phLink" runat="server" Visible='<%# (bool)Eval("LinkVarMi") %>'>
                                <a class="proje-link" href="<%#: Eval("Link") %>" target="_blank" rel="noopener noreferrer">Projeyi incele &rarr;</a>
                            </asp:PlaceHolder>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <%-- ================= DENEYİM ================= --%>
    <section id="deneyim" class="bolum bolum-koyu">
        <div class="kapsayici">
            <h2 class="bolum-baslik"><span>04.</span> Deneyim</h2>
            <ol class="zaman-cizelgesi">
                <%-- Veri: HakkimdaDTO.DeneyimListesi ("Tarih | Pozisyon | Kurum" satırlarından üretildi). --%>
                <asp:Repeater ID="rptDeneyimler" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <li class='<%# (bool)Eval("DevamEdiyorMu") ? "devam" : "" %>'>
                            <span class="tarih"><%#: Eval("Tarih") %></span>
                            <h3><%#: Eval("Pozisyon") %></h3>
                            <p class="kurum"><%#: Eval("Kurum") %></p>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
        </div>
    </section>

    <%-- ================= GALERİ ================= --%>
    <section id="galeri" class="bolum">
        <div class="kapsayici">
            <h2 class="bolum-baslik"><span>05.</span> Galeri ve Sertifikalar</h2>
            <div class="galeri-izgara">
                <asp:Repeater ID="rptGaleri" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <figure class="kart galeri-kart">
                            <%-- Görsel varsa resim, yoksa türünü gösteren bir kutu. --%>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("GorselVarMi") %>'>
                                <img src="<%#: ResolveUrl("~" + Eval("GorselYolu")) %>" alt="<%#: Eval("Baslik") %>" loading="lazy" />
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# !(bool)Eval("GorselVarMi") %>'>
                                <div class="galeri-yer-tutucu"><%#: Eval("Tur") %></div>
                            </asp:PlaceHolder>
                            <figcaption>
                                <span class="tarih"><%#: Eval("TarihMetni") %></span>
                                <h3><%#: Eval("Baslik") %></h3>
                                <p><%#: Eval("Aciklama") %></p>
                            </figcaption>
                        </figure>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <%-- ================= İLETİŞİM / BANA YAZ ================= --%>
    <section id="iletisim" class="bolum bolum-koyu">
        <div class="kapsayici iletisim-izgara">
            <div>
                <h2 class="bolum-baslik"><span>06.</span> Bana Yaz</h2>
                <p>Staj, proje ya da sadece merhaba demek için mesaj bırakabilirsiniz.</p>
                <p class="eposta">
                    <asp:HyperLink ID="hlEmail" runat="server" />
                </p>
            </div>

            <div class="kart form-kart">
                <%-- Sonuç kutusu: Başarı veya validation hataları burada listelenir. --%>
                <asp:Panel ID="pnlSonuc" runat="server" Visible="false">
                    <p><strong><asp:Literal ID="ltlSonucMesaj" runat="server" Mode="Encode" /></strong></p>
                    <ul>
                        <asp:Repeater ID="rptHatalar" runat="server">
                            <ItemTemplate><li><%#: Container.DataItem %></li></ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </asp:Panel>

                <%-- maxlength / required: Tarayıcıda ilk kontrol (kullanıcı deneyimi).
                     ASIL kontrol sunucuda FluentValidation ile yapılır; tarayıcı kontrolü atlatılabilir. --%>
                <label for="<%= txtAdSoyad.ClientID %>">Ad Soyad</label>
                <asp:TextBox ID="txtAdSoyad" runat="server" MaxLength="100" required="required" />

                <label for="<%= txtEmail.ClientID %>">E-posta</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" required="required" />

                <label for="<%= txtKonu.ClientID %>">Konu</label>
                <asp:TextBox ID="txtKonu" runat="server" MaxLength="150" required="required" />

                <label for="<%= txtMesaj.ClientID %>">Mesaj</label>
                <asp:TextBox ID="txtMesaj" runat="server" TextMode="MultiLine" Rows="5" MaxLength="2000" required="required" />

                <%-- Bal küpü (honeypot): İnsanlar bu alanı görmez. Spam botları tüm alanları
                     doldurduğu için bu alan doluysa mesaj bot'tan gelmiştir ve kaydedilmez. --%>
                <div class="bal-kupu" aria-hidden="true">
                    <asp:TextBox ID="txtWebsite" runat="server" TabIndex="-1" autocomplete="off" />
                </div>

                <asp:Button ID="btnGonder" runat="server" Text="Gönder" CssClass="buton" OnClick="btnGonder_Click" />
            </div>
        </div>
    </section>

</asp:Content>
