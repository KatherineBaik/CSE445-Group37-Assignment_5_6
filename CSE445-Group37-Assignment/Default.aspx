<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSE445_Group37_Assignment._Default" %>
<%@ Register Src="~/Pages/Controls/CaptchaControl.ascx" TagPrefix="uc" TagName="Captcha" %>
<%-- Work by: Dara --%>
<%-- Public default page: what the app does, how to sign up and test it, and the team's service directory with TryIt sections. --%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Recipe Box</title>
</head>
<body>
    <form id="formDefault" runat="server">
        <h1>Recipe Box (CSE 445 Group 37)</h1>
        <p>Deployment URL: <a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website37/Page0/Default.aspx">http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website37/Page0/Default.aspx</a></p>
        <p>Team and contribution: Dara Arbab 33%, Josh Azura 33%, Katherine Baik 33%</p>

        <h2>What Recipe Box does</h2>
        <p>
            Recipe Box lets you save and organize your recipes. Members keep a personal list of recipes,
            each with a rating, ingredients and instructions, and can add, edit, open and remove them.
            Staff manage the member accounts: they can see all members, reset a member's password and delete accounts.
        </p>
        <p>
            <button type="button" onclick="location.href='Pages/UserPage.aspx'">Member Page</button>
            <button type="button" onclick="location.href='Pages/StaffPage.aspx'">Staff Page</button>
            <button type="button" onclick="location.href='Pages/RegisterPage.aspx'">Sign Up</button>
            <button type="button" onclick="location.href='Pages/LoginPage.aspx'">Login</button>
        </p>

        <h2>How to sign up and test</h2>
        <ul>
            <li><b>Sign up:</b> click Sign Up, solve the captcha (Step 1), then choose a username and password.
                The password is encrypted locally with the team DLL before it is saved.</li>
            <li><b>Member test account:</b> username <code>user1</code>, password <code>password</code> (has two recipes).
                Click Member Page: you are sent to the login page first, then click "User Login".</li>
            <li><b>Staff test account:</b> username <code>TA</code>, password <code>Cse445!</code> (stored in Staff.xml).
                Click Staff Page, log in with "Staff Login".</li>
            <li><b>Access control test:</b> while logged out, the Member and Staff buttons always lead to the login page.
                A member cannot open the Staff page and staff cannot open the Member page. Once logged in, the login page sends you to your own page.</li>
            <li><b>Member page tests:</b> add a recipe such as name <code>Toast</code>, rating <code>4/5</code>,
                ingredients <code>Bread=2 slices;Butter=1 tbsp</code>; it appears in "My Recipes". Click it to open it, then remove it.</li>
            <li><b>Staff page tests:</b> reset user3's password, log out, log in as user3 with the new password. Delete a test account.</li>
        </ul>

        <h2>Service Directory</h2>
        <table border="1" cellpadding="6" style="border-collapse: collapse;">
            <tr>
                <th>Provider</th><th>Component type</th><th>Operation</th>
                <th>Parameters</th><th>Return type</th><th>Description</th><th>TryIt</th>
            </tr>

            <%-- Dara --%>
            <tr>
                <td>Dara Arbab</td><td>ASPX page</td><td>Default.aspx</td><td>-</td><td>-</td>
                <td>This public page: app description, test instructions, service directory and TryIt sections.</td>
                <td>This page</td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>ASPX page (Staff page)</td><td>StaffPage.aspx</td><td>-</td><td>-</td>
                <td>Staff only (Forms Security). Lists members from Member.xml, resets a member's password (encrypted with the team DLL) and deletes accounts (writes Member.xml).</td>
                <td><a href="Pages/StaffPage.aspx">Open (TA / Cse445!)</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>WCF service (SVC)</td><td>CaptchaService.GetCaptcha</td>
                <td>none</td><td>CaptchaResult (string Token, string ImageBase64)</td>
                <td>Creates a random 5-character code and returns a token plus a PNG image of the code.</td>
                <td><a href="#tryCaptcha">TryIt 1</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>WCF service (SVC)</td><td>CaptchaService.VerifyCaptcha</td>
                <td>string token, string answer</td><td>bool</td>
                <td>True if the answer matches the code for that token. Not case-sensitive. Each token works once and expires after 5 minutes.</td>
                <td><a href="#tryCaptcha">TryIt 1</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>WCF service (SVC)</td><td>DAService.GetRecipeList</td>
                <td>string username</td><td>string[]</td>
                <td>Reads Member.xml and returns the names of the member's recipes. Used for "My Recipes" on the Member page.</td>
                <td><a href="#tryList">TryIt 2</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>User control (ASCX)</td><td>CaptchaControl</td>
                <td>none (property: bool IsVerified)</td><td>-</td>
                <td>Captcha box used on the sign-up page. Calls GetCaptcha to show the image and VerifyCaptcha to check the answer.</td>
                <td><a href="#tryControl">TryIt 3</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>Global.asax</td><td>Application_Start, Session_Start, Application_PostAuthenticateRequest</td>
                <td>event handlers (object sender, EventArgs e)</td><td>void</td>
                <td>Records the start time and counts visitors (sessions). On each request, turns the Forms login ticket into a Member or Staff role for page authorization.</td>
                <td><a href="#tryGlobal">TryIt 4</a></td>
            </tr>
            <tr>
                <td>Dara Arbab</td><td>Forms Security + XML file</td><td>Web.config authorization, Staff.xml</td>
                <td>-</td><td>-</td>
                <td>Login redirection and role-based access to the Member and Staff pages. Staff credentials (encrypted) are stored in Staff.xml.</td>
                <td><a href="Pages/StaffPage.aspx">Staff Page</a></td>
            </tr>

            <%-- Katherine --%>
            <tr>
                <td>Katherine Baik</td><td>DLL library</td><td>KBUtilities.EncryptString / DecryptString</td>
                <td>string input, string key</td><td>string</td>
                <td>Local encryption/decryption used for every stored password (sign up, login, staff password reset).</td>
                <td><a href="Pages/KB%27s%20TryIt.aspx">KB TryIt</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>WCF service (SVC)</td><td>KBService.AuthenticateUser</td>
                <td>string username, string password</td><td>bool</td>
                <td>Login check for members against Member.xml.</td>
                <td><a href="Pages/KB%27s%20TryIt.aspx">KB TryIt</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>WCF service (SVC)</td><td>KBService.AuthenticateStaff</td>
                <td>string username, string password</td><td>bool</td>
                <td>Login check for staff against Staff.xml.</td>
                <td><a href="Pages/KB%27s%20TryIt.aspx">KB TryIt</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>WCF service (SVC)</td><td>KBService.GetRecipeData</td>
                <td>string username, int recipeID</td><td>string</td>
                <td>Returns a recipe's name, rating, ingredients and instructions as one string separated by semicolons.</td>
                <td><a href="Pages/KB%27s%20TryIt.aspx">KB TryIt</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>ASPX page</td><td>LoginPage.aspx</td><td>-</td><td>-</td>
                <td>Login page for members and staff.</td>
                <td><a href="Pages/LoginPage.aspx">Open page</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>ASPX page (Member page)</td><td>Recipe.aspx</td><td>-</td><td>-</td>
                <td>Shows one of the member's saved recipes (opened from "My Recipes").</td>
                <td><a href="Pages/UserPage.aspx">Member page</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>User control (ASCX)</td><td>IngredientsTable</td><td>-</td><td>-</td>
                <td>Table of a recipe's ingredients.</td>
                <td><a href="Pages/KB%27s%20TryIt.aspx">KB TryIt</a></td>
            </tr>
            <tr>
                <td>Katherine Baik</td><td>XML file</td><td>Member.xml</td><td>-</td><td>-</td>
                <td>Permanent storage of member accounts (encrypted passwords) and their recipes.</td>
                <td>Used by all member features</td>
            </tr>

            <%-- Josh --%>
            <tr>
                <td>Josh Azura</td><td>WCF service (SVC)</td><td>JAService.RegisterUser</td>
                <td>string username, string encryptedPassword</td><td>bool</td>
                <td>Creates a new account. Returns false if the username is empty or already taken.</td>
                <td><a href="Pages/JA%27s%20TryIt.aspx">JA TryIt</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>WCF service (SVC)</td><td>JAService.AddOrEditRecipe</td>
                <td>string username, string recipeName, string rating, string[] ingredientNames, string[] ingredientAmounts, string instruction</td><td>bool</td>
                <td>Adds a recipe to the member's list in Member.xml, or replaces the recipe with the same name.</td>
                <td><a href="Pages/JA%27s%20TryIt.aspx">JA TryIt</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>WCF service (SVC)</td><td>JAService.RemoveRecipe</td>
                <td>string username, string recipeName</td><td>bool</td>
                <td>Removes a recipe from the member's list in Member.xml.</td>
                <td><a href="Pages/JA%27s%20TryIt.aspx">JA TryIt</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>Cookie</td><td>RecipeBoxUser</td>
                <td>key: Username (string)</td><td>-</td>
                <td>Remembers the username for 7 days. Never stores the password.</td>
                <td><a href="Pages/JA%27s%20TryIt.aspx">JA TryIt</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>User control (ASCX)</td><td>WelcomeUser</td>
                <td>none (reads the cookie)</td><td>-</td>
                <td>Shows "Welcome back, name" when the cookie exists.</td>
                <td><a href="Pages/JA%27s%20TryIt.aspx">JA TryIt</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>ASPX page</td><td>RegisterPage.aspx</td><td>-</td><td>-</td>
                <td>Sign-up page (self-enrollment) with captcha. Encrypts the password locally with the team DLL and calls RegisterUser.</td>
                <td><a href="Pages/RegisterPage.aspx">Open page</a></td>
            </tr>
            <tr>
                <td>Josh Azura</td><td>ASPX page (Member page)</td><td>UserPage.aspx</td><td>-</td><td>-</td>
                <td>Member only (Forms Security). Lists the member's recipes and lets them add, edit and remove recipes.</td>
                <td><a href="Pages/UserPage.aspx">Open (user1 / password)</a></td>
            </tr>
        </table>

        <h2 id="tryCaptcha">TryIt 1: CaptchaService</h2>
        <p>Captcha service URL: <asp:Label ID="LabelServiceUrl" runat="server" /></p>
        <p><asp:Button ID="ButtonGetCaptcha" runat="server" Text="Call GetCaptcha()" OnClick="ButtonGetCaptcha_Click" /></p>
        <p>Image: <asp:Image ID="ImageTest" runat="server" Visible="false" /></p>
        <p>Token: <asp:TextBox ID="TextBoxToken" runat="server" Width="320" /></p>
        <p>Answer: <asp:TextBox ID="TextBoxTestAnswer" runat="server" /></p>
        <p><asp:Button ID="ButtonVerifyCaptcha" runat="server" Text="Call VerifyCaptcha(token, answer)" OnClick="ButtonVerifyCaptcha_Click" /></p>
        <p>Result: <asp:Label ID="LabelVerifyResult" runat="server" /></p>

        <h2 id="tryList">TryIt 2: DAService.GetRecipeList</h2>
        <p>Username: <asp:TextBox ID="TextBoxListUser" runat="server" Text="user1" />
            <asp:Button ID="ButtonGetRecipeList" runat="server" Text="Call GetRecipeList(username)" OnClick="ButtonGetRecipeList_Click" /></p>
        <p>Result: <asp:Label ID="LabelRecipeList" runat="server" /></p>

        <h2 id="tryControl">TryIt 3: CaptchaControl user control</h2>
        <uc:Captcha ID="Captcha1" runat="server" />

        <h2 id="tryGlobal">TryIt 4: Global.asax</h2>
        <p>Application started at: <asp:Label ID="LabelStartTime" runat="server" /></p>
        <p>Visitors since start: <asp:Label ID="LabelVisitors" runat="server" /></p>
        <p>Your session started at: <asp:Label ID="LabelSessionStart" runat="server" /></p>
        <p>(Open this page in a private window or another browser and the visitor count goes up by 1.)</p>
        <p>Your login (role set by Application_PostAuthenticateRequest): <asp:Label ID="LabelLogin" runat="server" /></p>
    </form>
</body>
</html>
