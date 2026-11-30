using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group37_Assignment.Controls
{
    public partial class IngredientsTable : System.Web.UI.UserControl
    {
        List<TableRow> ingredientsTableData = new List<TableRow>();
        int nextID = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            // fetch recipe data, given member's username and recipe index

            // get username
            string name = "user1"; // fallback?
            HttpCookie cookie = Request.Cookies["RecipeBoxUser"];
            if (cookie != null && !string.IsNullOrEmpty(cookie["Username"])) name = cookie["Username"];

            // fetch data
            ReleaseKBServiceReference.KBServiceClient proxy = ServiceClients.KB();
            int recipeId; int.TryParse(Request.QueryString["id"], out recipeId); // set by the list on UserPage (Dara)
            string data = proxy.GetRecipeData(name, recipeId);

            string[] formatted = FormatData(data);
            List<string[]> formattedIngredients = FormatIngredientData(formatted[2]);

            // load table
            foreach (string[] pair in formattedIngredients)
            {
                ingredientsTableData.Add(CreateTableRow(pair[0], pair[1], nextID));
                nextID++;
            }

            UpdateIngredientsTableView();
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

        private List<string[]> FormatIngredientData(string data)
        {
            List<string[]> result = new List<string[]>();
            string[] split = data.Split(';');
            for(int i = 0; i < split.Count() - 1; ++i)
            {
                string[] pair = split[i].Split(',');
                result.Add(pair);
            }

            return result;
        }

        //---------------------

        // NOTE: THis doesn't really work as intended
        protected void ButtonDelete_Click(object sender, CommandEventArgs e)
        {
            string id = "row" + e.CommandArgument.ToString();

            // find index from ID
            for (int i = 0; i < ingredientsTableData.Count; ++i)
            {
                if (ingredientsTableData[i].ID == id)
                {
                    ingredientsTableData.RemoveAt(i);
                    break;
                }
            }

            UpdateIngredientsTableView();
        }

        // NOTE: THis doesn't really work as intended
        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            TableRow row = CreateTableRow("ingredient name here", "amount", nextID);
            nextID++;
            ingredientsTableData.Add(row);

            UpdateIngredientsTableView();
        }

        // dynamically create table based on table data
        private void UpdateIngredientsTableView()
        {
            for (int i = 0; i < ingredientsTableData.Count; i++)
            {
                TableIngredientsView.Rows.Add(ingredientsTableData[i]);
            }
        }

        //---------------------

        // helper to create a new row in the table
        private TableRow CreateTableRow(string name, string amount, int IDnum)
        {
            TableRow row = new TableRow();
            row.ID = $"row{IDnum}";

            TableCell ingredientCell = CreateTextBoxTableCell(name, 300, "ingredient", IDnum);
            TableCell amountCell = CreateTextBoxTableCell(amount, 100, "amount", IDnum);

            // create table cell that has a delete button
            Button deleteButton = new Button();
            deleteButton.Text = "delete";
            deleteButton.ID = $"delete{IDnum}";
            deleteButton.Command += ButtonDelete_Click;
            deleteButton.CommandArgument = $"{IDnum}";

            TableCell deleteCell = new TableCell();
            deleteCell.Controls.Add(deleteButton);

            // add all cells to row
            row.Controls.Add(ingredientCell);
            row.Controls.Add(amountCell);
            row.Controls.Add(deleteCell);

            return row;
        }

        // helper to create a table cell that has a text box inside of it
        private TableCell CreateTextBoxTableCell(string value, int width, string IDtype, int IDnum)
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