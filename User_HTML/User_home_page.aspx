<%@ Page 
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="User_home_page.aspx.cs" 
    Inherits="Empower_Her_1.User_HTML.User_home_page"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
%>


<asp:Content 
    ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_Css/User_home_page.css") %>"
          rel="stylesheet" />

</asp:Content>


<asp:Content 
    ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="dashboard">

        <!-- TITLE -->
        <h1>Dashboard</h1>


        <!-- WELCOME BOX -->
        <div class="welcome-box">

            <div class="welcome-text">

                <h2>Welcome back, <asp:Literal ID="litUserName" runat="server" /></h2>

                <p>
                    Keep learning keep growing and<br />
                    be an inspiration.
                </p>

<a href="User_Courses.aspx" class="keep-learning-btn">
    Keep Learning
</a>

            </div>

            <div class="welcome-image">

                <img src="../User_Images/girl.png"
                     alt="Welcome" />

            </div>

        </div>


        <!-- STATISTICS -->
        <div class="dashboard-stats">

            <div class="stat-card">

                <h3>My Learning</h3>

                <div class="stat-number">
                    <asp:Literal ID="litEnrollments" runat="server" />
                </div>

                <p>Courses Enrolled</p>

            </div>


            <div class="stat-card">

                <h3>Products</h3>

                <div class="stat-number">
                    <asp:Literal ID="litProducts" runat="server" />
                </div>

                <p>Products Listed</p>

            </div>


            <div class="stat-card">

                <h3>Schemes</h3>

                <div class="stat-number">
                    <asp:Literal ID="litSchemes" runat="server" />
                </div>

                <p>Schemes Available</p>

            </div>


            <div class="stat-card">

                <h3>Courses</h3>

                <div class="stat-number">
                    <asp:Literal ID="litCourses" runat="server" />
                </div>

                <p>Courses Available</p>

            </div>

        </div>


        <!-- BOTTOM SECTION -->
        <div class="dashboard-bottom">


            <!-- CONTINUE LEARNING -->
            <div class="continue-learning">

                <h2>Continue Learning</h2>

                <div class="learning-card">

                    <img src="../User_Images/User_cources5.jpg.png"
                         alt="Embroidery Basics" />

                    <div class="learning-info">

                        <h3><asp:Literal ID="litLatestCourse" runat="server" /></h3>

                        <p>
                            <asp:Literal ID="litLatestCourseDescription" runat="server" />
                        </p>

<a href="User_Courses.aspx" class="continue-btn">
    Continue
</a>

                    </div>

                </div>

            </div>


            <!-- RECENT NOTIFICATIONS -->
            <div class="recent-notifications">

                <div class="notification-title">

                    <h2>Recent Notifications</h2>

                    <a href="User_Notifications.aspx">
                        View All
                    </a>

                </div>


                <asp:Repeater ID="rptRecentNotifications" runat="server">
                    <ItemTemplate><div class="notification-item"><p><%#: Eval("Message") %></p><small><%#: Eval("CreatedOn", "{0:dd MMM yyyy}") %></small></div></ItemTemplate>
                </asp:Repeater>

            </div>

        </div>

    </div>

</asp:Content>
