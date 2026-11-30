<%@ Page Language="C#" %>
<% Session.Clear(); Session.Abandon(); Response.Redirect("~/Guest_HTML/Login.aspx", true); %>
