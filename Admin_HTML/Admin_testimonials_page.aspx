<%@ Page Title="Testimonials"
    Language="C#"
    MasterPageFile="~/Admin_HTML/Admin_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="Admin_testimonials_page.aspx.cs"
    Inherits="Empower_Her_1.Admin_HTML.Admin_testimonials_page" %>


<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/Admin_CSS/admin_testimonials_page_css.css") %>?v=3"
        rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="testimonial-container">


        <div class="testimonial-header">

            <div class="testimonial-title">

                <h2>Testimonial</h2>

                <p>Manage users Testimonial</p>

            </div>

            <asp:Button ID="btnAddTestimonial" runat="server"
                Text="＋ Add Testimonial"
                CssClass="add-testimonial-btn"
                CausesValidation="false"
                OnClick="btnAddTestimonial_Click" />

        </div>

        <asp:Label ID="lblTestimonialMessage" runat="server" CssClass="testimonial-message" />


        <asp:TextBox
            ID="txtSearch"
            runat="server"
            CssClass="testimonial-search"
            AutoPostBack="true"
            OnTextChanged="txtSearch_TextChanged"
            placeholder="⌕  Search Testimonial.....">
        </asp:TextBox>


        <div class="testimonial-table-wrapper">

            <asp:GridView
                ID="gvTestimonials"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="testimonial-table"
                GridLines="None"
                OnRowCommand="gvTestimonials_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="Id"
                        HeaderText="id" />

                    <asp:BoundField
                        DataField="UserName"
                        HeaderText="User" />

                    <asp:BoundField
                        DataField="Feedback"
                        HeaderText="Feedback" />

                    <asp:TemplateField
                        HeaderText="Rating">

                        <ItemTemplate>

                            <span class="status-active">
                                <%# Eval("Rating") %>
                            </span>

                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='testimonial-status status-<%# Convert.ToString(Eval("Status")).ToLowerInvariant() %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>


                    <asp:TemplateField
                        HeaderText="Action">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnEdit"
                                runat="server"
                                CssClass='<%# Convert.ToString(Eval("Status")) == "Approved" ? "testimonial-action reject-testimonial" : "testimonial-action approve-testimonial" %>'
                                CommandName="ToggleTestimonialStatus"
                                CommandArgument='<%# Eval("Id") %>'
                                ToolTip="Approve or reject this testimonial">
                                <%# Convert.ToString(Eval("Status")) == "Approved" ? "Reject" : "Approve" %>
                            </asp:LinkButton>


                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                CssClass="testimonial-action delete-testimonial"
                                CommandName="DeleteTestimonial"
                                CommandArgument='<%# Eval("Id") %>'
                                ToolTip="Delete Testimonial"
                                OnClientClick="return confirm('Are you sure you want to delete this testimonial?');">

                                <i class="fa-solid fa-trash"></i>

                            </asp:LinkButton>

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

        <asp:Panel ID="pnlTestimonialForm" runat="server" CssClass="testimonial-modal-overlay" Visible="false">
            <div class="testimonial-modal" role="dialog" aria-modal="true" aria-labelledby="testimonialFormTitle">
                <h3 id="testimonialFormTitle"><asp:Label ID="lblTestimonialFormTitle" runat="server" Text="Add Testimonial" /></h3>
                <asp:HiddenField ID="hfTestimonialId" runat="server" />

                <label for="<%= txtDisplayName.ClientID %>">Name *</label>
                <asp:TextBox ID="txtDisplayName" runat="server" CssClass="testimonial-input" MaxLength="100" />

                <label for="<%= txtLocation.ClientID %>">Location</label>
                <asp:TextBox ID="txtLocation" runat="server" CssClass="testimonial-input" MaxLength="100" />

                <label for="<%= txtFeedback.ClientID %>">Feedback *</label>
                <asp:TextBox ID="txtFeedback" runat="server" CssClass="testimonial-input" TextMode="MultiLine" Rows="5" />

                <label for="<%= ddlRating.ClientID %>">Rating</label>
                <asp:DropDownList ID="ddlRating" runat="server" CssClass="testimonial-input">
                    <asp:ListItem Text="No rating" Value="" />
                    <asp:ListItem Text="5 - Excellent" Value="5" />
                    <asp:ListItem Text="4 - Good" Value="4" />
                    <asp:ListItem Text="3 - Average" Value="3" />
                    <asp:ListItem Text="2 - Fair" Value="2" />
                    <asp:ListItem Text="1 - Poor" Value="1" />
                </asp:DropDownList>

                <label for="<%= ddlTestimonialStatus.ClientID %>">Status</label>
                <asp:DropDownList ID="ddlTestimonialStatus" runat="server" CssClass="testimonial-input">
                    <asp:ListItem Text="Pending review" Value="Pending" />
                    <asp:ListItem Text="Approved" Value="Approved" />
                    <asp:ListItem Text="Rejected" Value="Rejected" />
                </asp:DropDownList>

                <asp:Label ID="lblTestimonialFormError" runat="server" CssClass="testimonial-form-error" />
                <div class="testimonial-modal-actions">
                    <asp:Button ID="btnSaveTestimonial" runat="server" Text="Save Testimonial" CssClass="testimonial-save-btn" OnClick="btnSaveTestimonial_Click" />
                    <asp:Button ID="btnCancelTestimonial" runat="server" Text="Cancel" CssClass="testimonial-cancel-btn" CausesValidation="false" OnClick="btnCancelTestimonial_Click" />
                </div>
            </div>
        </asp:Panel>

    </div>

</asp:Content>
