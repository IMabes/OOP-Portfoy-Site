<%@ Page Title="Veritabanı Modeli" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="VeritabaniModeli.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.VeritabaniModeli" %>
<%--
    Veritabanının CANLI modeli: Tablolar, kolonlar, veri tipleri, PK / FK ve kayıt sayıları
    doğrudan SQL Server'ın kendi şema bilgisinden (INFORMATION_SCHEMA) okunur.
    ".edmx indir" butonu EF modelini Visual Studio'nun diyagram olarak açabildiği dosyaya yazar.
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="kart model-ust">
        <div>
            <p class="soluk">Bağlantı (SQL Server / Entity Framework Code First)</p>
            <strong class="mono"><asp:Literal ID="ltlBaglanti" runat="server" Mode="Encode" /></strong>
        </div>
        <div>
            <p class="soluk">Tablo sayısı</p>
            <strong class="mono"><asp:Literal ID="ltlTabloSayisi" runat="server" /></strong>
        </div>
        <asp:Button ID="btnEdmx" runat="server" Text=".edmx modelini indir" CssClass="buton" OnClick="btnEdmx_Click" />
    </div>

    <p class="soluk">İlişki: <span class="mono">Kategoriler (1) ──&lt; Projeler (N)</span> — Projeler.KategoriId, Kategoriler.Id'ye bağlı yabancı anahtardır (FK).</p>

    <div class="model-izgara">
        <asp:Repeater ID="rptTablolar" runat="server">
            <ItemTemplate>
                <div class="kart model-tablo">
                    <h3><%#: Eval("TabloAdi") %> <span class="soluk">(<%#: Eval("KayitSayisi") %> kayıt)</span></h3>
                    <table class="tablo">
                        <asp:Repeater ID="rptKolonlar" runat="server" DataSource='<%# Eval("Kolonlar") %>'>
                            <ItemTemplate>
                                <tr>
                                    <td class="anahtar"><%#: Eval("Anahtar") %></td>
                                    <td><%#: Eval("KolonAdi") %></td>
                                    <td class="mono soluk"><%#: Eval("VeriTipi") %></td>
                                    <td class="soluk"><%# (bool)Eval("BosOlabilir") ? "NULL" : "NOT NULL" %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
