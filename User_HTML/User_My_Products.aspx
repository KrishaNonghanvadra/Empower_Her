<%@ Page Title="My Products"
    Language="C#"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="User_My_Products.aspx.cs"
    Inherits="Empower_Her_1.User_HTML.User_My_Products" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_CSS/User_My_Products.css") %>"
        rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="products-page">

        <!-- PAGE HEADER -->
        <div class="products-header">

            <div>
                <h1>My Products</h1>
                <p>Showcase your handmade products to the world.</p>
            </div>

            <a href="User_Add_Product.aspx" class="add-product-link">
                ＋ Add Product
            </a>

        </div>

        <!-- SEARCH BAR -->
        <div class="product-search">
            <span class="search-icon">
                <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="11" cy="11" r="8"></circle>
                    <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                </svg>
            </span>
            <asp:TextBox
                ID="txtSearch"
                runat="server"
                placeholder="Search products....."
                AutoPostBack="true"
                OnTextChanged="txtSearch_TextChanged"
                CssClass="search-input" />
        </div>

        <!-- STATUS / ERROR MESSAGES -->
        <asp:Label ID="lblMessage" runat="server"
            CssClass="page-message" />

        <!-- NO-DATA MESSAGE -->
        <asp:Panel ID="pnlNoProducts" runat="server" Visible="false">
            <div class="no-products">
                <p>You have not listed any products yet.</p>
                <a href="User_Add_Product.aspx" class="add-product-link">
                    ＋ Add Your First Product
                </a>
            </div>
        </asp:Panel>

        <!-- PRODUCTS GRID (Repeater) -->
        <div class="products-grid">

            <asp:Repeater ID="rptProducts" runat="server"
                OnItemCommand="rptProducts_ItemCommand">

                <ItemTemplate>

                    <div class="product-card">

                        <!-- Product image -->
                        <img src='<%# ResolveUrl(
                            string.IsNullOrWhiteSpace(
                                Eval("ImageUrl") as string)
                            ? "~/User_Images/no_image.svg"
                            : Eval("ImageUrl").ToString()) %>'
                             alt='<%# Eval("ProductName") %>'
                             onerror="this.src='../User_Images/no_image.svg'" />

                        <div class="product-info">

                            <h3><%# Eval("ProductName") %></h3>

                            <p class="product-category">
                                <%# Eval("Category") %>
                            </p>

                            <p class="product-price">
                                ₹<%# string.Format("{0:0.00}",
                                    Eval("Price")) %>
                            </p>

                            <!-- Status badge -->
                            <span class='status-badge status-<%#
                                Eval("Status").ToString().ToLower() %>'>
                                <%# Eval("Status") %>
                            </span>

                        </div>

                        <!-- Action buttons -->
                        <div class="product-actions">

                            <asp:LinkButton
                                ID="btnEdit"
                                runat="server"
                                CommandName="EditProduct"
                                CommandArgument='<%# Eval("ProductId") %>'
                                CssClass="action-btn edit-btn"
                                CausesValidation="false"
                                ToolTip="Edit product">
                                Edit
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                CommandName="DeleteProduct"
                                CommandArgument='<%# Eval("ProductId") %>'
                                CssClass="action-btn delete-btn"
                                CausesValidation="false"
                                ToolTip="Delete product"
                                OnClientClick="return confirm('Delete this product?');">
                                Delete
                            </asp:LinkButton>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

    </div>

</asp:Content>
