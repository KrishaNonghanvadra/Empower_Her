<%@ Page Title="Courses"
    Language="C#"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="User_Courses.aspx.cs"
    Inherits="Empower_Her_1.User_HTML.User_Courses" %>


<asp:Content
    ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_CSS/User_Courses.css") %>"
        rel="stylesheet" />

</asp:Content>


<asp:Content
    ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="courses-page">


        <!-- ================= PAGE HEADER ================= -->

        <div class="courses-header">

            <h1>
                Courses
            </h1>

            <p>
                Manage learning courses and modules
            </p>

        </div>


        <!-- ================= SEARCH ================= -->

        <div class="course-search">

            <span class="search-icon">
                ⌕
            </span>

            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search courses....." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" />

        </div>


        <!-- ================= COURSE LIST ================= -->

        <div class="courses-container">


            <div class="courses-grid">
                <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand">
                    <ItemTemplate>
                        <div class="course-card">
                            <img src='<%# ResolveUrl(Eval("ThumbnailUrl").ToString()) %>' alt="Course" />
                            <div class="course-info">
                                <h3><%#: Eval("CourseTitle") %></h3>
                                <p><%#: Eval("Category") %></p>
                                <p><%#: Eval("Description") %></p>
                                <asp:HyperLink ID="lnkLesson" runat="server" CssClass="youtube-link" NavigateUrl='<%# Eval("VideoUrl") %>' Text="Open course" Target="_blank" />
                                <asp:Button ID="btnEnroll" runat="server" Text="Enroll" CommandName="Enroll" CommandArgument='<%# Eval("CourseId") %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>


            </div>
            <asp:Label ID="lblCourseMessage" runat="server" EnableViewState="false" />


        </div>


    </div>


</asp:Content>
