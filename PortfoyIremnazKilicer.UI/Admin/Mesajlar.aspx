<%@ Page Title="Gelen Mesajlar" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true"
    CodeBehind="Mesajlar.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Admin.Mesajlar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="kart">
        <p class="soluk">Henüz mesaj yok.</p>
    </asp:Panel>

    <div class="mesaj-listesi">
        <asp:Repeater ID="rptMesajlar" runat="server" OnItemCommand="rptMesajlar_ItemCommand">
            <ItemTemplate>
                <div class='kart mesaj-kart <%# (bool)Eval("OkunduMu") ? "" : "okunmadi" %>'>
                    <div class="mesaj-ust">
                        <div>
                            <strong><%#: Eval("Konu") %></strong><br />
                            <span class="soluk"><%#: Eval("AdSoyad") %> &lt;<%#: Eval("Email") %>&gt;</span>
                        </div>
                        <span class="tarih"><%#: Eval("Tarih", "{0:dd.MM.yyyy HH:mm}") %></span>
                    </div>
                    <p class="mesaj-metin"><%#: Eval("Mesaj") %></p>
                    <div class="form-butonlar">
                        <asp:LinkButton runat="server" CssClass="buton buton-kucuk" CommandName="Okundu" CommandArgument='<%# Eval("Id") %>'
                            Visible='<%# !(bool)Eval("OkunduMu") %>'>Okundu işaretle</asp:LinkButton>
                        <asp:LinkButton runat="server" CssClass="buton buton-kucuk buton-tehlike" CommandName="Sil" CommandArgument='<%# Eval("Id") %>'
                            OnClientClick="return confirm('Bu mesaj silinsin mi?');">Sil</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
