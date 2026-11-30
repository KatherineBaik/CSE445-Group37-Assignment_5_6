<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="JA's TryIt.aspx.cs" Inherits="CSE445_Group37_Assignment.Pages.TryIt.JATryIt" %>
<%@ Register Src="../Controls/WelcomeUser.ascx" TagPrefix="uc" TagName="WelcomeUser" %>

<%-- Work by: Josh Azura --%>
<%-- This is the Try-It page and directory for my Assignment 5 components --%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JA Components</title>
    <link rel="stylesheet" href="../CSS/JATryIt.css" />
</head>
<body>
    <form id="formJATryIt" runat="server">
        <div>
            <h2>Josh Azura - Component Directory</h2>
            <hr />

            <table border="1" cellpadding="6" style="border-collapse: collapse;">
                <tr>
                    <th>Provider</th><th>Type</th><th>Operation</th>
                    <th>Parameters</th><th>Return</th><th>Description</th><th>Test</th>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>WCF service (SVC)</td><td>RegisterUser</td>
                    <td>string username, string encryptedPassword</td><td>bool</td>
                    <td>Creates a new account. Returns false if the username is empty or already taken.</td>
                    <td>RegisterUser test below</td>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>Cookie</td><td>RecipeBoxUser</td>
                    <td>key: Username (string)</td><td>-</td>
                    <td>Remembers the registered username for 7 days. Never stores the password.</td>
                    <td>Cookie test below</td>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>User control (ASCX)</td><td>WelcomeUser</td>
                    <td>none (reads the cookie)</td><td>-</td>
                    <td>Shows "Welcome back, name" when the cookie exists, otherwise "Welcome!".</td>
                    <td>WelcomeUser test below</td>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>ASPX page</td><td>RegisterPage</td>
                    <td>username, password, retype</td><td>-</td>
                    <td>Sign-up page. Encrypts locally with the team DLL, calls RegisterUser, sets the cookie.</td>
                    <td><a href="../RegisterPage.aspx">Open page</a></td>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>WCF service (SVC)</td><td>AddOrEditRecipe</td>
                    <td>string username, string recipeName, string rating, string[] ingredientNames, string[] ingredientAmounts, string instruction</td><td>bool</td>
                    <td>Adds a recipe to the user's list in Member.xml, or replaces it if a recipe with that name already exists. Returns false if the user is not found or the input is invalid.</td>
                    <td>AddOrEditRecipe test below</td>
                </tr>
                <tr>
                    <td>Josh Azura</td><td>WCF service (SVC)</td><td>RemoveRecipe</td>
                    <td>string username, string recipeName</td><td>bool</td>
                    <td>Removes a recipe from the user's list in Member.xml. Returns false if the user or recipe is not found.</td>
                    <td>RemoveRecipe test below</td>
                </tr>
            </table>

            <h3>RegisterUser service</h3>
            <p>Username: <asp:TextBox ID="TextBoxTestUser" runat="server"></asp:TextBox></p>
            <p>Password: <asp:TextBox ID="TextBoxTestPassword" runat="server" TextMode="Password"></asp:TextBox></p>
            <p><asp:Button ID="ButtonTestRegister" runat="server" Text="Try it" OnClick="ButtonTestRegister_Click" /></p>
            <p>Result: <asp:Label ID="LabelRegisterResult" runat="server"></asp:Label></p>
            <hr />

            <h3>AddOrEditRecipe service</h3>
            <p>Username: <asp:TextBox ID="TextBoxAddUser" runat="server"></asp:TextBox></p>
            <p>Recipe name: <asp:TextBox ID="TextBoxAddRecipeName" runat="server"></asp:TextBox></p>
            <p>Rating: <asp:TextBox ID="TextBoxAddRating" runat="server"></asp:TextBox></p>
            <p>Ingredients (name=amount;name=amount): <asp:TextBox ID="TextBoxAddIngredients" runat="server" Width="300px"></asp:TextBox></p>
            <p>Instructions: <asp:TextBox ID="TextBoxAddInstructions" runat="server" TextMode="MultiLine" Rows="3" Columns="40"></asp:TextBox></p>
            <p><asp:Button ID="ButtonTestAddRecipe" runat="server" Text="Try it" OnClick="ButtonTestAddRecipe_Click" /></p>
            <p>Result: <asp:Label ID="LabelAddRecipeResult" runat="server"></asp:Label></p>
            <hr />

            <h3>RemoveRecipe service</h3>
            <p>Username: <asp:TextBox ID="TextBoxRemoveUser" runat="server"></asp:TextBox></p>
            <p>Recipe name: <asp:TextBox ID="TextBoxRemoveRecipeName" runat="server"></asp:TextBox></p>
            <p><asp:Button ID="ButtonTestRemoveRecipe" runat="server" Text="Try it" OnClick="ButtonTestRemoveRecipe_Click" /></p>
            <p>Result: <asp:Label ID="LabelRemoveRecipeResult" runat="server"></asp:Label></p>
            <hr />

            <h3>RecipeBoxUser cookie</h3>
            <p>Name to save: <asp:TextBox ID="TextBoxCookieName" runat="server"></asp:TextBox></p>
            <p>
                <asp:Button ID="ButtonSaveCookie" runat="server" Text="Save cookie" OnClick="ButtonSaveCookie_Click" />
                <asp:Button ID="ButtonReadCookie" runat="server" Text="Read cookie" OnClick="ButtonReadCookie_Click" />
                <asp:Button ID="ButtonClearCookie" runat="server" Text="Clear cookie" OnClick="ButtonClearCookie_Click" />
            </p>
            <p>Cookie value: <asp:Label ID="LabelCookieResult" runat="server"></asp:Label></p>
            <hr />

            <h3>WelcomeUser user control</h3>
            <p>Save a cookie in section 2 and this greeting updates:</p>
            <uc:WelcomeUser ID="WelcomeUser1" runat="server" />
        </div>
    </form>
</body>
</html>