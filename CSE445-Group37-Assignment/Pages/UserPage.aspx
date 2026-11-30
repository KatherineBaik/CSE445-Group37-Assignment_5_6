<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserPage.aspx.cs" Inherits="CSE445_Group37_Assignment.Pages.UserPage" %>
<%@ Register Src="~/Pages/Controls/WelcomeUser.ascx" TagPrefix="uc" TagName="WelcomeUser" %>

<%-- Work by: Josh Azura --%>
<%-- This is the member User page. It shows the user's recipes and lets them add, edit, and remove recipes. --%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>My Recipes</title>
    <link rel="stylesheet" href="CSS/UserPage.css" />
</head>
<body>
    <form id="formUserPage" runat="server">
        <div>
            <!-- Header -->
            <uc:WelcomeUser ID="WelcomeUser1" runat="server" />
            <asp:Button ID="ButtonLogout" runat="server" Text="Logout" OnClick="ButtonLogout_Click" />
            <hr />

            <!-- Recipe list (Work by: Dara) - filled from DAService.GetRecipeList -->
            <h3>My Recipes</h3>
            <p>Click a recipe name to open its page.</p>
            <asp:BulletedList ID="BulletedListRecipes" runat="server" DisplayMode="HyperLink" />
            <asp:Label ID="LabelNoRecipes" runat="server" Text="You have no recipes yet. Add one below." Visible="False" />
            <hr />

            <!-- Add / Edit recipe (uses AddOrEditRecipe) -->
            <h3>Add / Edit Recipe</h3>
            <p>Recipe name: <asp:TextBox ID="TextBoxRecipeName" runat="server"></asp:TextBox></p>
            <p>Rating: <asp:TextBox ID="TextBoxRating" runat="server"></asp:TextBox></p>
            <p>Ingredients (name=amount;name=amount): <asp:TextBox ID="TextBoxIngredients" runat="server" Width="300px"></asp:TextBox></p>
            <p>Instructions: <asp:TextBox ID="TextBoxInstructions" runat="server" TextMode="MultiLine" Rows="3" Columns="40"></asp:TextBox></p>
            <p><asp:Button ID="ButtonSave" runat="server" Text="Save Recipe" OnClick="ButtonSave_Click" /></p>
            <p>Result: <asp:Label ID="LabelSaveResult" runat="server"></asp:Label></p>
            <hr />

            <!-- Remove recipe (uses RemoveRecipe) -->
            <h3>Remove Recipe</h3>
            <p>Recipe name: <asp:TextBox ID="TextBoxRemoveName" runat="server"></asp:TextBox></p>
            <p><asp:Button ID="ButtonRemove" runat="server" Text="Remove Recipe" OnClick="ButtonRemove_Click" /></p>
            <p>Result: <asp:Label ID="LabelRemoveResult" runat="server"></asp:Label></p>
        </div>
    </form>
</body>
</html>