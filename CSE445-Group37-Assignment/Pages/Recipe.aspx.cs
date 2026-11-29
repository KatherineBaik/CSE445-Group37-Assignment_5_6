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
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            string data = proxy.GetRecipeData(name, 0); // TODO: Change later

            if (data == "") return; // early exit

            // clean data by splitting into list
            string[] formattedData = FormatData(data);

            // populate name
            LabelName.Text = formattedData[0];

            // populate rating data
            LabelRating.Text = formattedData[1];

            // populate table with recipe ingredient data
            // TODO

            // populate text box with instructions data
            TextBoxInstructions.Text = formattedData[3];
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

        protected void buttonAddRow_Click(object sender, EventArgs e)
        {
            // get number of rows currently
            int count = TableIngredients.Rows.Count;

            TableRow row = createTableRow("ingredient name here", "amount", count);
            TableIngredients.Rows.Add(row);

            // TODO: populate database? given member's username and recipe ID?
        }

        // helper to create a new row in the table
        private TableRow createTableRow(string name, string amount, int IDnum)
        {
            TableRow row = new TableRow();
            row.ID = $"row{IDnum}";

            // create table cell for ingredient name
            TableCell ingredientCell = createTextBoxTableCell(name, 300, "ingredient", IDnum);

            // create table cell for amount of ingredient
            TableCell amountCell = createTextBoxTableCell(amount, 100, "amount", IDnum);

            // create table cell that has a delete button
            Button deleteButton = new Button();
            deleteButton.Text = "delete";
            deleteButton.ID = $"delete{IDnum}";

            TableCell deleteCell = new TableCell();
            deleteCell.Controls.Add(deleteButton);

            // add all cells to row
            row.Controls.Add(ingredientCell);
            row.Controls.Add(amountCell);
            row.Controls.Add(deleteCell);

            return row;
        }

        // helper to create a table cell that has a text box inside of it
        private TableCell createTextBoxTableCell(string value, int width, string IDtype, int IDnum)
        {
            TableCell cell = new TableCell();
            TextBox textbox = new TextBox();
            textbox.Width = width;
            textbox.Text = value;
            textbox.ID = $"{IDtype}{IDnum}";

            cell.Controls.Add(textbox);
            return cell;
        }
    }
}