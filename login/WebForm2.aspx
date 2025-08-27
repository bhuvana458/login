<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="login.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login page</title>
    <link href="login.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:TextBox ID="txtusername" runat="server">Username</asp:TextBox><br />
        <asp:TextBox ID="txtpassword" runat="server">Password</asp:TextBox><br />
        <asp:Button ID="button" runat="server" Text="login" onclick="btnLogin_click" />
    </form>
   
</body>
</html>
