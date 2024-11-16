<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Captcha.ascx.cs" Inherits="Assignment5_WebApp.Captcha" %>

<div>
    <asp:Label ID="lblCaptcha" runat="server" Text=""></asp:Label>
    <asp:TextBox ID="txtCaptcha" runat="server"></asp:TextBox>
    <asp:CustomValidator ID="cvCaptcha" runat="server" ControlToValidate="txtCaptcha" OnServerValidate="cvCaptcha_ServerValidate" ErrorMessage="Incorrect captcha."></asp:CustomValidator>
</div>
