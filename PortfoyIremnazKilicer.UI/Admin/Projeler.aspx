<%@ Page Title="Projeler" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Projeler.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.Projeler" %>
<%--
    Tüm yönetim sayfaları aynı düzeni izler:
      Solda liste (Repeater + Düzenle/Sil), sağda ekleme/düzenleme formu.
      HiddenField (hfId): 0 ise "yeni kayıt", 0'dan büyükse "bu Id'li kaydı güncelle".
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="admin-izgara">
        <div class="kart tablo-kap">
            <%-- Kategori filtresi: Seçim değişince sayfa sunucuya gider (AutoPostBack) ve
                 ProjeManager.GetirKategoriyeGore(kategoriId) ile sadece o kategorinin projeleri listelenir. --%>
            <div class="filtre-satiri">
                <label>Kategori:</label>
                <asp:DropDownList ID="ddlFiltre" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltre_SelectedIndexChanged" />
            </div>
            <table class="tablo">
                <thead>
                    <tr><th>#</th><th>Başlık</th><th>Kategori</th><th>Durum</th><th>Sitede</th><th></th></tr>
                </thead>
                <tbody>
                    <%-- OnItemCommand: Satırdaki Düzenle/Sil butonlarına tıklanınca çalışır.
                         CommandName hangi buton olduğunu, CommandArgument hangi kayıt olduğunu söyler. --%>
                    <asp:Repeater ID="rptProjeler" runat="server" OnItemCommand="rptProjeler_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("SiraNo") %></td>
                                <td><%#: Eval("Baslik") %></td>
                                <td><%#: Eval("KategoriAdi") %></td>
                                <td><%#: Eval("Durum") %></td>
                                <td><span class='durum <%# (bool)Eval("AktifMi") ? "durum-aktif" : "durum-pasif" %>'><%# (bool)Eval("AktifMi") ? "Aktif" : "Gizli" %></span></td>
                                <td class="islemler">
                                    <asp:LinkButton runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Id") %>'>Düzenle</asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="sil" CommandName="Sil" CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Bu proje silinsin mi? Bu işlem geri alınamaz.');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <div class="kart admin-form">
            <h2><asp:Literal ID="ltlFormBaslik" runat="server" Text="Yeni Proje" /></h2>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />

            <label>Başlık</label>
            <asp:TextBox ID="txtBaslik" runat="server" MaxLength="150" />

            <label>Kategori</label>
            <asp:DropDownList ID="ddlKategori" runat="server" />

            <label>Açıklama</label>
            <asp:TextBox ID="txtAciklama" runat="server" TextMode="MultiLine" Rows="4" MaxLength="1000" />

            <label>Teknolojiler (virgülle ayırın)</label>
            <asp:TextBox ID="txtTeknolojiler" runat="server" MaxLength="300" placeholder="ESP32, MQTT, FastAPI" />

            <div class="iki-sutun">
                <div>
                    <label>Rol</label>
                    <asp:TextBox ID="txtRol" runat="server" MaxLength="150" />
                </div>
                <div>
                    <label>Durum</label>
                    <asp:DropDownList ID="ddlDurum" runat="server">
                        <asp:ListItem>Tamamlandı</asp:ListItem>
                        <asp:ListItem>Devam ediyor</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <label>Link (GitHub vb., boş bırakılabilir)</label>
            <asp:TextBox ID="txtLink" runat="server" MaxLength="250" placeholder="https://github.com/..." />

            <label>Sıra No</label>
            <asp:TextBox ID="txtSiraNo" runat="server" TextMode="Number" Text="0" />

            <label class="onay"><asp:CheckBox ID="chkAktif" runat="server" Checked="true" /> Sitede göster</label>

            <div class="form-butonlar">
                <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="buton" OnClick="btnKaydet_Click" />
                <asp:Button ID="btnYeni" runat="server" Text="Temizle" CssClass="buton buton-cizgi" OnClick="btnYeni_Click" />
            </div>
        </div>
    </div>
</asp:Content>
