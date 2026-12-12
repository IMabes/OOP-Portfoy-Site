<%@ Page Title="Kategoriler" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Kategoriler.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.Kategoriler" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="admin-izgara">
        <div class="kart tablo-kap">
            <table class="tablo">
                <thead><tr><th>Sıra</th><th>Ad</th><th>Proje sayısı</th><th>Sitede</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptKategoriler" runat="server" OnItemCommand="rptKategoriler_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("SiraNo") %></td>
                                <td><%#: Eval("Ad") %></td>
                                <td><%#: Eval("ProjeSayisi") %></td>
                                <td><span class='durum <%# (bool)Eval("AktifMi") ? "durum-aktif" : "durum-pasif" %>'><%# (bool)Eval("AktifMi") ? "Aktif" : "Gizli" %></span></td>
                                <td class="islemler">
                                    <asp:LinkButton runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Id") %>'>Düzenle</asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="sil" CommandName="Sil" CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Bu kategori silinsin mi?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <div class="kart admin-form">
            <h2><asp:Literal ID="ltlFormBaslik" runat="server" Text="Yeni Kategori" /></h2>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <label>Kategori adı</label>
            <asp:TextBox ID="txtAd" runat="server" MaxLength="100" />
            <label>Açıklama</label>
            <asp:TextBox ID="txtAciklama" runat="server" MaxLength="300" />
            <label>Sıra No</label>
            <asp:TextBox ID="txtSiraNo" runat="server" TextMode="Number" Text="0" />
            <label class="onay"><asp:CheckBox ID="chkAktif" runat="server" Checked="true" /> Sitede göster</label>
            <p class="soluk">İçinde proje olan kategori silinemez (iş kuralı Business katmanında).</p>
            <div class="form-butonlar">
                <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="buton" OnClick="btnKaydet_Click" />
                <asp:Button ID="btnYeni" runat="server" Text="Temizle" CssClass="buton buton-cizgi" OnClick="btnYeni_Click" />
            </div>
        </div>
    </div>
</asp:Content>
