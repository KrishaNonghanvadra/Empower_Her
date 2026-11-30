<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin_Setup.aspx.cs" Inherits="Empower_Her_1.Admin_Setup" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Set Up Administrator</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <style>
        body{font-family:Arial,sans-serif;background:#f5f6fa;margin:0;display:flex;min-height:100vh;align-items:center;justify-content:center;color:#242238}
        .card{background:#fff;padding:32px;border-radius:14px;box-shadow:0 8px 30px #0001;width:min(430px,calc(100% - 40px))}
        h1{margin-top:0;color:#7746a6}.field{display:block;width:100%;box-sizing:border-box;padding:12px;margin:8px 0 18px;border:1px solid #d8d4df;border-radius:7px}
        .button{background:#7746a6;color:white;border:0;padding:12px 18px;border-radius:7px;cursor:pointer}.message{display:block;margin:16px 0;color:#b42318}.help{color:#625e6d;line-height:1.5}
    </style>
</head>
<body>
    <form id="form1" runat="server" class="card">
        <h1>Set Up Administrator</h1>
        <p class="help">For local development only. This setup closes after an active Admin account exists. Sign in with an active account you registered; your existing password is not changed.</p>
        <asp:Label ID="lblSetupMessage" runat="server" CssClass="message" EnableViewState="false" />
        <asp:Panel ID="pnlSetupForm" runat="server">
            <label for="txtEmail">Registered email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="field" TextMode="Email" MaxLength="150" />
            <label for="txtPassword">Current password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="field" TextMode="Password" MaxLength="100" />
            <asp:Button ID="btnPromote" runat="server" Text="Set Up Admin Account" CssClass="button" OnClick="btnPromote_Click" />
        </asp:Panel>
        <p><a href="Login.aspx">Back to login</a> · <a href="Register.aspx">Register an account</a></p>
    </form>
</body>
</html>
