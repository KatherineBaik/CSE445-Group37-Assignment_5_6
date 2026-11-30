<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSE445_Group37_Assignment._Default" %>
<%@ Register Src="~/Pages/Controls/CaptchaControl.ascx" TagPrefix="uc" TagName="Captcha" %>
<%-- Work by: Dara --%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Recipe Box</title>
</head>
<body>
    <form id="formDefault" runat="server">
        <h1>Recipe Box</h1>
        <p>
            Recipe Box lets you save and organize your recipes. Sign up for a free account,
            then log in to add, edit and remove recipes from your list.
        </p>
        <p>
            <%-- Login and Sign Up pages are built by Katherine and Josh in the team project. --%>
            <a href="Pages/LoginPage.aspx">Login</a> |
            <a href="Pages/RegisterPage.aspx">Sign Up</a>
        </p>

        <h2>Service Directory</h2>
        <p>Captcha service URL: <asp:Label ID="LabelServiceUrl" runat="server" /></p>
        <table border="1" cellpadding="6" style="border-collapse: collapse;">
            <tr>
                <th>Provider</th><th>Component type</th><th>Operation</th>
                <th>Parameters</th><th>Return type</th><th>Description</th><th>TryIt</th>
            </tr>
            <tr>
                <td>Dara</td><td>WCF service (SVC)</td><td>GetCaptcha</td>
                <td>none</td><td>CaptchaResult (string Token, string ImageBase64)</td>
                <td>Creates a random 5-character code and returns a token plus a PNG image of the code.</td>
                <td><a href="#tryService">TryIt 1</a></td>
            </tr>
            <tr>
                <td>Dara</td><td>WCF service (SVC)</td><td>VerifyCaptcha</td>
                <td>string token, string answer</td><td>bool</td>
                <td>True if the answer matches the code for that token. Not case-sensitive. Each token works once and expires after 5 minutes.</td>
                <td><a href="#tryService">TryIt 1</a></td>
            </tr>
            <tr>
                <td>Dara</td><td>User control (ASCX)</td><td>CaptchaControl</td>
                <td>none (property: bool IsVerified)</td><td>-</td>
                <td>Captcha box for the sign-up page. Calls GetCaptcha to show the image and VerifyCaptcha to check the answer.</td>
                <td><a href="#tryControl">TryIt 2</a></td>
            </tr>
            <tr>
                <td>Dara</td><td>Global.asax</td><td>Application_Start, Session_Start</td>
                <td>event handlers (object sender, EventArgs e)</td><td>void</td>
                <td>Application_Start records the start time and resets the visitor counter. Session_Start adds 1 to the counter for each new visitor.</td>
                <td><a href="#tryGlobal">TryIt 3</a></td>
            </tr>
        </table>

        <h2 id="tryService">TryIt 1: CaptchaService</h2>
        <p><asp:Button ID="ButtonGetCaptcha" runat="server" Text="Call GetCaptcha()" OnClick="ButtonGetCaptcha_Click" /></p>
        <p>Image: <asp:Image ID="ImageTest" runat="server" Visible="false" /></p>
        <p>Token: <asp:TextBox ID="TextBoxToken" runat="server" Width="320" /></p>
        <p>Answer: <asp:TextBox ID="TextBoxTestAnswer" runat="server" /></p>
        <p><asp:Button ID="ButtonVerifyCaptcha" runat="server" Text="Call VerifyCaptcha(token, answer)" OnClick="ButtonVerifyCaptcha_Click" /></p>
        <p>Result: <asp:Label ID="LabelVerifyResult" runat="server" /></p>

        <h2 id="tryControl">TryIt 2: CaptchaControl user control</h2>
        <uc:Captcha ID="Captcha1" runat="server" />

        <h2 id="tryGlobal">TryIt 3: Global.asax</h2>
        <p>Application started at: <asp:Label ID="LabelStartTime" runat="server" /></p>
        <p>Visitors since start: <asp:Label ID="LabelVisitors" runat="server" /></p>
        <p>Your session started at: <asp:Label ID="LabelSessionStart" runat="server" /></p>
        <p>(Open this page in a private window or another browser and the visitor count goes up by 1.)</p>
    </form>
</body>
</html>
