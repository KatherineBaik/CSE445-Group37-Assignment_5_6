using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group37_Assignment.Pages
{
    public partial class UserPage : System.Web.UI.Page
    {   
        // Work by Josh Azura
        // This reads the username from the cookie. Returns null if not logged in.
        private string GetUser()
        {
            HttpCookie cookie = Request.Cookies["RecipeBoxUser"];
            if (cookie == null)
            {
                return null;
            }
            return cookie["Username"];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(GetUser()))
            {
                Response.Redirect("LoginPage.aspx");
            }
        }
        // Work by: Dara
        // Fills "My Recipes" from DAService.GetRecipeList. Runs in PreRender (after the button
        // handlers), so a recipe saved or removed in this same click is already reflected.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            Services.IDAService proxy = ServiceClients.DA();
            string[] names = proxy.GetRecipeList(GetUser());
            ((System.ServiceModel.ICommunicationObject)proxy).Close();

            BulletedListRecipes.Items.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                // The list position is the recipe index Recipe.aspx passes to GetRecipeData.
                BulletedListRecipes.Items.Add(new ListItem(names[i], "Recipe.aspx?id=" + i));
            }
            LabelNoRecipes.Visible = names.Length == 0;
        }

        // This runs when the Save Recipe button is clicked.
        protected void ButtonSave_Click(object sender, EventArgs e)
        {
            string[] pairs = TextBoxIngredients.Text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            string[] names = new string[pairs.Length];
            string[] amounts = new string[pairs.Length];

            for (int i = 0; i < pairs.Length; i++)
            {
                string[] p = pairs[i].Split('=');
                names[i] = p[0].Trim();
                amounts[i] = p.Length > 1 ? p[1].Trim() : "";
            }

            ReleaseJAServiceReference.JAServiceClient proxy = ServiceClients.JA();
            bool saved = proxy.AddOrEditRecipe(GetUser(), TextBoxRecipeName.Text.Trim(), TextBoxRating.Text.Trim(), names, amounts, TextBoxInstructions.Text.Trim());
            LabelSaveResult.Text = saved ? "Saved" : "Cannot save recipe.";
        }

        // This runs when the Remove Recipe button is clicked.
        protected void ButtonRemove_Click(object sender, EventArgs e)
        {
            ReleaseJAServiceReference.JAServiceClient proxy = ServiceClients.JA();
            bool removed = proxy.RemoveRecipe(GetUser(), TextBoxRemoveName.Text.Trim());
            LabelRemoveResult.Text = removed ? "Removed" : "Recipe not found";
        }

        // This runs when the Logout button is clicked.
        protected void ButtonLogout_Click(object sender, EventArgs e)
        {
            HttpCookie cookie = new HttpCookie("RecipeBoxUser");
            cookie.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Add(cookie);
            System.Web.Security.FormsAuthentication.SignOut(); // (Dara) end the Forms Security login too
            Response.Redirect("LoginPage.aspx");
        }
    }
}