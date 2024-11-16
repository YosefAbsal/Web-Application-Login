<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="YourNamespace.Staff" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Page</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Staff Dashboard</h2>
        <p>Welcome, <%: User.Identity.Name %>!</p>

        <p>This page is accessible only to staff members.</p>
    </form>
</body>
</html>
