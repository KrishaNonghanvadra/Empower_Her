<%@ Page Title="Government Schemes" Language="C#" MasterPageFile="~/User_HTML/User_Master_Page.Master" AutoEventWireup="true" CodeBehind="User_Government_Schemes.aspx.cs" Inherits="Empower_Her_1.User_HTML.User_Government_Schemes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="<%= ResolveUrl("~/User_CSS/User_Government_Schemes.css") %>" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="schemes-page">
        <div class="schemes-header"><h1>Government Schemes</h1><p>Explore government schemes for women empowerment.</p></div>
        <div class="scheme-search"><span class="search-icon">⌕</span><asp:TextBox ID="txtSearch" runat="server" placeholder="Search schemes..." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" /></div>
        <div class="schemes-list">
            <asp:Repeater ID="rptSchemes" runat="server" OnItemCommand="rptSchemes_ItemCommand">
                <ItemTemplate>
                    <div class="scheme-card"><div class="scheme-image"><img src="../User_Images/pmloan.png" alt="Government scheme" /></div>
                        <div class="scheme-info"><h3><%#: Eval("SchemeName") %></h3><p><%#: Eval("Description") %></p><span class="scheme-category"><%#: Eval("Category") %></span>
                            <asp:LinkButton ID="btnApply" runat="server" Text="Apply" CommandName="Apply" CommandArgument='<%# Eval("SchemeId") %>' /></div></div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:Label ID="lblSchemeMessage" runat="server" EnableViewState="false" />
    </div>
</asp:Content>
