<%@ Page Title="Galeri" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Galeri.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.GaleriSayfasi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div class="admin-izgara">
        <div class="kart tablo-kap">
            <table class="tablo">
                <thead><tr><th>Görsel</th><th>Başlık</th><th>Tür</th><th>Tarih</th><th>Sitede</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptGaleri" runat="server" OnItemCommand="rptGaleri_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("GorselVarMi") %>'>
                                        <img class="kucuk-gorsel" src="<%#: ResolveUrl("~" + Eval("GorselYolu")) %>" alt="" />
                                    </asp:PlaceHolder>
                                    <asp:PlaceHolder runat="server" Visible='<%# !(bool)Eval("GorselVarMi") %>'><span class="soluk">—</span></asp:PlaceHolder>
                                </td>
                                <td><%#: Eval("Baslik") %></td>
                                <td><%#: Eval("Tur") %></td>
                                <td><%#: Eval("TarihMetni") %></td>
                                <td><span class='durum <%# (bool)Eval("AktifMi") ? "durum-aktif" : "durum-pasif" %>'><%# (bool)Eval("AktifMi") ? "Aktif" : "Gizli" %></span></td>
                                <td class="islemler">
                                    <asp:LinkButton runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Id") %>'>Düzenle</asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="sil" CommandName="Sil" CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Bu kayıt silinsin mi?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <div class="kart admin-form">
            <h2><asp:Literal ID="ltlFormBaslik" runat="server" Text="Yeni Galeri Kaydı" /></h2>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <asp:HiddenField ID="hfGorselYolu" runat="server" />

            <label>Başlık</label>
            <asp:TextBox ID="txtBaslik" runat="server" MaxLength="200" />
            <label>Açıklama</label>
            <asp:TextBox ID="txtAciklama" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
            <div class="iki-sutun">
                <div>
                    <label>Tür</label>
                    <asp:DropDownList ID="ddlTur" runat="server">
                        <asp:ListItem>Sertifika</asp:ListItem>
                        <asp:ListItem>Etkinlik</asp:ListItem>
                        <asp:ListItem>Proje</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div>
                    <label>Tarih</label>
                    <asp:TextBox ID="txtTarih" runat="server" TextMode="Date" />
                </div>
            </div>
            <label>Görsel (jpg / png / webp, en fazla 3 MB — boş bırakılabilir)</label>
            <asp:FileUpload ID="fuGorsel" runat="server" accept=".jpg,.jpeg,.png,.webp" />
            <asp:Panel ID="pnlMevcutGorsel" runat="server" Visible="false" CssClass="mevcut-gorsel">
                <asp:Image ID="imgMevcut" runat="server" />
                <label class="onay"><asp:CheckBox ID="chkGorselKaldir" runat="server" /> Görseli kaldır</label>
            </asp:Panel>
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
