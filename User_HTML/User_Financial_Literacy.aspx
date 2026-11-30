<%@ Page Title="Financial Literacy"
    Language="C#"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="User_Financial_Literacy.aspx.cs"
    Inherits="Empower_Her_1.User_HTML.User_Financial_Literacy" %>


<asp:Content
    ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_Css/User_Financial_Literacy.css") %>"
        rel="stylesheet" />

</asp:Content>


<asp:Content
    ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="financial-page">


        <!-- ================= PAGE HEADER ================= -->

        <div class="financial-header">

            <h1>
                Financial Literacy
            </h1>

            <p>
                Learn how to manage your money wisely.
            </p>

        </div>


        <!-- ================= FINANCIAL CATEGORIES ================= -->

        <div class="financial-categories">
            <asp:Repeater ID="rptTopics" runat="server">
                <ItemTemplate><div class="financial-card savings-card"><div class="financial-icon">💡</div><h3><%#: Eval("TopicTitle") %></h3><p><%#: Eval("Category") %></p><p><%#: Eval("Content") %></p></div></ItemTemplate>
            </asp:Repeater>
        </div>


        <!-- ================= RECOMMENDED ================= -->

        <div class="recommended-section">

            <h2>
                Recommended for you
            </h2>


            <div class="recommended-grid">
                <asp:Repeater ID="rptCourses" runat="server">
                    <ItemTemplate><div class="recommended-card"><div class="recommended-info"><h3><%#: Eval("CourseTitle") %></h3><p><%#: Eval("LessonCount") %> Lessons</p></div></div></ItemTemplate>
                </asp:Repeater>


            </div>

        </div>
        <asp:Label ID="lblFinancialMessage" runat="server" EnableViewState="false" />


    </div>


</asp:Content>
