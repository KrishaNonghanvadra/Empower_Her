<%@ Page Title="Edit Profile"
    Language="C#"
    MasterPageFile="~/User_HTML/User_Master_Page.Master"
    AutoEventWireup="true"
    CodeBehind="User_Edit_Profile.aspx.cs"
    Inherits="Empower_Her_1.User_HTML.User_Edit_Profile" %>


<asp:Content
    ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <link href="<%= ResolveUrl("~/User_Css/User_Edit_Profile.css") %>"
        rel="stylesheet" />

</asp:Content>


<asp:Content
    ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="edit-profile-page">


        <!-- ================= PAGE HEADER ================= -->

        <div class="edit-profile-header">

            <h1>
                Edit Profile
            </h1>

            <p>
                Update your personal information.
            </p>

        </div>


        <!-- ================= FORM CARD ================= -->

        <div class="edit-profile-card">


            <!-- LEFT COLUMN -->

            <div class="form-column">


                <!-- Full Name -->

                <div class="form-group">

                    <label>
                        Full Name
                    </label>

                    <asp:TextBox ID="txtName" runat="server" />

                </div>


                <!-- Email -->

                <div class="form-group">

                    <label>
                        Email
                    </label>

                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />

                </div>


                <!-- Phone Number -->

                <div class="form-group">

                    <label>
                        Phone Number
                    </label>

                    <asp:TextBox ID="txtMobile" runat="server" />

                </div>


                <!-- Gender -->

                <div class="form-group">

                    <label>
                        Gender
                    </label>

                    <asp:TextBox ID="txtGender" runat="server" />

                </div>


            </div>


            <!-- RIGHT COLUMN -->

            <div class="form-column">


                <!-- Date of Birth -->

                <div class="form-group">

                    <label>
                        Date Of Birth
                    </label>

                    <asp:TextBox ID="txtDateOfBirth" runat="server" TextMode="Date" />

                </div>


                <!-- Village / City -->

                <div class="form-group">

                    <label>
                        Village/ City
                    </label>

                    <asp:TextBox ID="txtCity" runat="server" />

                </div>


                <!-- State -->

                <div class="form-group">

                    <label>
                        State
                    </label>

                    <asp:TextBox ID="txtState" runat="server" />

                </div>


                <!-- Pincode -->

                <div class="form-group">

                    <label>
                        Pincode
                    </label>

                    <asp:TextBox ID="txtPincode" runat="server" />

                </div>


            </div>


            <!-- BUTTONS -->

            <div class="form-buttons">

                <a href="User_My_Profile.aspx"
                   class="cancel-btn">

                    Cancel

                </a>


                <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" CssClass="save-btn" OnClick="btnSaveProfile_Click" />

                <asp:Label ID="lblProfileMessage" runat="server" EnableViewState="false" />

            </div>


        </div>


    </div>


</asp:Content>
