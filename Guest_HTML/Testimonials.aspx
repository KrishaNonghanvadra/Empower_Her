<%@ Page Title="Testimonials"
    Language="C#"
    MasterPageFile="~/Guest_HTML/Guest_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="Testimonials.aspx.cs"
    Inherits="Empower_Her_1.Testimonials" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="../Guest_CSS/testimonials_css.css"
        rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <section class="testimonials-page">

        <!-- Heading -->
        <div class="testimonials-heading">

            <h1>
                What <span>Women Say</span>
            </h1>

            <p>
                Real stories from real women.
            </p>

        </div>


        <asp:Panel ID="pnlNoTestimonials" runat="server"
            CssClass="no-testimonials" Visible="false">
            No approved testimonials are available yet. Check back soon.
        </asp:Panel>

        <!-- Testimonials Cards -->
        <div class="testimonials-grid">
            <asp:Repeater ID="rptTestimonials" runat="server">
                <ItemTemplate>
                    <div class="testimonial-card"><div class="quote-mark">“</div>
                        <p class="testimonial-text"><%#: Eval("Feedback") %></p>
                        <div class="testimonial-user"><img src="images/icon-park_women.png" alt="Community member" class="feature-icon" />
                            <div class="user-info"><h3><%#: Eval("DisplayName") %></h3><p><%#: Eval("Location") %></p></div>
                        </div>
                        <div class="stars"><%#: Eval("Stars") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

    </section>

</asp:Content>
