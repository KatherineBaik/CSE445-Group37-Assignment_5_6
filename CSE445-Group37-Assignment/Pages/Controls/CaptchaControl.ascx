<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CaptchaControl.ascx.cs" Inherits="CSE445_Group37_Assignment.Controls.CaptchaControl" %>
<%-- Work by: Dara --%>
<%-- Captcha box: shows an image from CaptchaService and checks what the user types. --%>
<div>
    <asp:Image ID="ImageCaptcha" runat="server" AlternateText="captcha" />
    <asp:Button ID="ButtonNew" runat="server" Text="New image" OnClick="ButtonNew_Click" CausesValidation="false" />
    <br />
    Type the characters: <asp:TextBox ID="TextBoxAnswer" runat="server" />
    <asp:Button ID="ButtonVerify" runat="server" Text="Verify" OnClick="ButtonVerify_Click" CausesValidation="false" />
    <asp:Label ID="LabelResult" runat="server" />
</div>
