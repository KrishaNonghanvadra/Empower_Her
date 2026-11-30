<%@ Page Title="Notifications"
    Language="C#"
    MasterPageFile="~/Admin_HTML/Admin_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="Admin_notifications_page.aspx.cs"
    Inherits="Empower_Her_1.Admin_HTML.Admin_notifications_page" %>


<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/Admin_CSS/admin_notifications_page_css.css") %>?v=3"
        rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="notification-container">


        <!-- Page Header -->

        <div class="notification-title">

            <h2>Send Notifications</h2>

            <p>send notification to all user</p>

            <asp:Button ID="btnOpenNotification" runat="server"
                Text="＋ New Notification"
                CssClass="open-notification-btn"
                CausesValidation="false"
                OnClick="btnOpenNotification_Click" />

        </div>

        <asp:Label ID="lblResult" runat="server" CssClass="notification-result" />

        <asp:Panel ID="pnlNotificationModal" runat="server" CssClass="notification-modal-overlay" Visible="false">
        <div class="notification-content notification-modal-card">


            <!-- LEFT FORM -->

            <div class="notification-form">


                <!-- Title -->

                <div class="form-group">

                    <asp:Label
                        ID="lblTitle"
                        runat="server"
                        Text="Title"
                        CssClass="form-label">
                    </asp:Label>


                    <asp:TextBox
                        ID="txtTitle"
                        runat="server"
                        CssClass="notification-input"
                        placeholder="Enter notification title">
                    </asp:TextBox>

                </div>


                <!-- Message -->

                <div class="form-group">

                    <asp:Label
                        ID="lblMessage"
                        runat="server"
                        Text="Message"
                        CssClass="form-label">
                    </asp:Label>


                    <asp:TextBox
                        ID="txtMessage"
                        runat="server"
                        CssClass="notification-message"
                        TextMode="MultiLine"
                        Rows="5"
                        placeholder="Enter notification message">
                    </asp:TextBox>

                </div>


                <!-- Type -->

                <div class="form-group small-group">

                    <asp:Label
                        ID="lblType"
                        runat="server"
                        Text="Type"
                        CssClass="form-label">
                    </asp:Label>


                    <asp:DropDownList
                        ID="ddlType"
                        runat="server"
                        CssClass="notification-dropdown">

                        <asp:ListItem Text="General"
                            Value="General">
                        </asp:ListItem>

                        <asp:ListItem Text="Course"
                            Value="Course">
                        </asp:ListItem>

                        <asp:ListItem Text="Government Scheme"
                            Value="Government Scheme">
                        </asp:ListItem>

                        <asp:ListItem Text="Financial Literacy"
                            Value="Financial Literacy">
                        </asp:ListItem>

                        <asp:ListItem Text="Important"
                            Value="Important">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>


                <!-- Send To -->

                <div class="form-group small-group">

                    <asp:Label
                        ID="lblSendTo"
                        runat="server"
                        Text="Send To"
                        CssClass="form-label">
                    </asp:Label>


                    <asp:DropDownList
                        ID="ddlSendTo"
                        runat="server"
                        CssClass="notification-dropdown">

                        <asp:ListItem Text="All Users"
                            Value="All Users">
                        </asp:ListItem>

                        <asp:ListItem Text="Course Students"
                            Value="Course Students">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>


                <!-- Send Button -->

                <asp:Button
                    ID="btnSendNotification"
                    runat="server"
                    Text="Send Notification"
                    CssClass="send-notification-btn"
                    OnClick="btnSendNotification_Click" />

                <asp:Button ID="btnCancelNotification" runat="server"
                    Text="Cancel"
                    CssClass="cancel-notification-btn"
                    CausesValidation="false"
                    OnClick="btnCancelNotification_Click" />


                <!-- Message -->

            </div>
        </div>
        </asp:Panel>

    </div>

</asp:Content>
