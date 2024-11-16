<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment5_WebApp.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Welcome to Our Application</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Welcome to our Web Application</h1>
        <p>To get started, please sign up or log in.</p>
        <asp:Button ID="btnMember" runat="server" Text="Member Page" OnClick="btnMember_Click" />
        <asp:Button ID="btnStaff" runat="server" Text="Staff Page" OnClick="btnStaff_Click" />
        
        <h2>Service Directory</h2>
        <table border="1">
            <tr>
                <th>Provider Name</th>
                <th>Component Type</th>
                <th>Operation Name</th>
                <th>Parameters</th>
                <th>Return Type</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>Yahia Alqurnawi</td>
                <td>WSDL Service</td>
                <td>filter</td>
                <td>string input</td>
                <td>string</td>
                <td>Filters out stop words from input text.</td>
            </tr>
        </table>
    </form>
</body>
</html>
