<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Assignment 5 - Default Page</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align: center;">
            <h1>Welcome to the Assignment 5 Web Application</h1>
            <p>This application provides the following features:</p>
            <ul>
                <li>Member Registration and Login</li>
                <li>Staff Management</li>
                <li>Service Directory for Component Testing</li>
            </ul>
            <p>Use the buttons below to navigate:</p>
            <asp:Button ID="btnMember" runat="server" Text="Member Page" OnClick="RedirectToMember" />
            <asp:Button ID="btnStaff" runat="server" Text="Staff Page" OnClick="RedirectToStaff" />
            <p>If you are not logged in, you will be redirected to the Login page.</p>

            <h2>Service Directory</h2>
            <table border="1" style="margin: 0 auto;">
                <tr>
                    <th>Provider</th>
                    <th>Component Type</th>
                    <th>Operation Name</th>
                    <th>Parameters</th>
                    <th>Return Type</th>
                    <th>TryIt Link</th>
                </tr>
                <tr>
                    <td>Member 1</td>
                    <td>DLL</td>
                    <td>EncryptPassword</td>
                    <td>string password</td>
                    <td>string</td>
                    <td><a href="TryIt.aspx">Test EncryptPassword</a></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
