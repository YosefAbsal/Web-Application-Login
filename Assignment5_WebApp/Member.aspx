<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="Assignment5_WebApp.Member" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Member Page</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Welcome, <%: User.Identity.Name %>!</h2>
        <p>Enter text to filter:</p>
        <asp:TextBox ID="txtInput" runat="server" TextMode="MultiLine" Rows="5" Columns="50"></asp:TextBox>
        <br />
        <asp:Button ID="btnFilter" runat="server" Text="Filter Text" OnClick="btnFilter_Click" />
        <br />
        <asp:Label ID="lblOutput" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
