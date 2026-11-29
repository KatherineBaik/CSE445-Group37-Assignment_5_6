using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group37_Assignment.Pages
{
    public partial class LoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Work by: Katherine Baik
        protected void ButtonUserLogin_Click(object sender, EventArgs e)
        {
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            bool result = proxy.AuthenticateUser(TextBoxUsername.Text, TextBoxPassword.Text);

            // if return true, set session cookie and redirect to next page
            // otherwise show "username or password is incorrect" message
            if (result)
            {
                // (modified Josh's code) This saves the username in a cookie for 7 days
                HttpCookie cookie = new HttpCookie("RecipeBoxUser");
                cookie["Username"] = TextBoxUsername.Text;
                cookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(cookie);

                //TODO: Redirect to Member Page
                LabelInvalidLogin.Visible = false; // "../Page#/Member.aspx"

                Response.Redirect("Recipe.aspx"); // remove later
            }
            else
            {
                LabelInvalidLogin.Visible = true;
            }
        }

        // Work by: Katherine Baik
        protected void ButtonStaffLogin_Click(object sender, EventArgs e)
        {
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            bool result = proxy.AuthenticateStaff(TextBoxUsername.Text, TextBoxPassword.Text);

            // if return true, set session cookie and redirect to staff page
            // otherwise show "username or password is incorrect" message
            if (result)
            {
                // (modified Josh's code) This saves the username in a cookie for 7 days
                HttpCookie cookie = new HttpCookie("RecipeBoxUser");
                cookie["Username"] = TextBoxUsername.Text;
                cookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(cookie);

                // TODO: Redirect to Staff Page
                LabelInvalidLogin.Visible = false; // "../Page#/Staff.aspx"
            }
            else
            {
                LabelInvalidLogin.Visible = true;
            }
        }
    }
}