<%@ Page Title="Notifications"
    Language="C#"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="User_Notifications.aspx.cs"
    Inherits="Empower_Her_1.User_HTML.User_Notifications" %>


<asp:Content
    ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_Css/User_Notifications.css") %>"
        rel="stylesheet" />

</asp:Content>


<asp:Content
    ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="notifications-page">


        <!-- ================= PAGE HEADER ================= -->

        <div class="notifications-header">

            <h1>
                Notifications
            </h1>

            <p>
                Stay updated with the latest alerts and updates.
            </p>

        </div>


        <!-- ================= NOTIFICATIONS LIST ================= -->

        <div class="notifications-list">


            <asp:Repeater ID="rptNotifications" runat="server">
                <ItemTemplate>
                    <div class="notification-item">
                        <div class="notification-icon">♧</div>
                        <div class="notification-message"><p><%#: Eval("Message") %></p></div>
                        <div class="notification-time"><%#: Eval("CreatedOn", "{0:dd MMM yyyy}") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblNotificationsMessage" runat="server" EnableViewState="false" />


        </div>


    </div>


</asp:Content>
