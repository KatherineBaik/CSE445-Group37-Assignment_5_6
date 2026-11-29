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
            // TODO: fetch recipe data, given member's username and recipe ID?
            // populate rating data
            
            // populate table with recipe ingredient data

            // populate text box with instructions data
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