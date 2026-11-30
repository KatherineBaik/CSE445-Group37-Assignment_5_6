using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group37_Assignment.Pages
{
    // Work by Katherine Baik
    public partial class Recipe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // fetch recipe data, given member's username and recipe index

            // get username
            string name = "user1"; // fallback
            HttpCookie cookie = Request.Cookies["RecipeBoxUser"];
            if (cookie != null && !string.IsNullOrEmpty(cookie["Username"])) name = cookie["Username"];

            // fetch data
            ReleaseKBServiceReference.KBServiceClient proxy = ServiceClients.KB();
            int recipeId; int.TryParse(Request.QueryString["id"], out recipeId); // set by the list on UserPage (Dara)
            string data = proxy.GetRecipeData(name, recipeId);

            if (data == "") return; // early exit

            // clean data by splitting into list
            string[] formattedData = FormatData(data);

            LabelName.Text = formattedData[0]; // name
            LabelRating.Text = formattedData[1]; // rating data
            TextBoxInstructions.Text = formattedData[3]; // instructions data
        }

        // helper to format raw data returned from service call?
        // this code is very shitty
        private string[] FormatData(string data)
        {
            string[] formatted = new string[4]; // name, rating, ingredients (as string), instructions

            string[] beforeIngredients = data.Split('['); // should split into 2
            string[] afterIngredients = beforeIngredients[1].Split(']'); // should split into ingredients and instructions

            formatted[0] = beforeIngredients[0].Split(';')[0];
            formatted[1] = beforeIngredients[0].Split(';')[1];
            formatted[2] = afterIngredients[0];
            formatted[3] = afterIngredients[1];

            return formatted;
        }
    }
}