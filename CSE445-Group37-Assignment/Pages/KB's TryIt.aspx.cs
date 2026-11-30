using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Group37_Assignment.Pages.TryIt
{
    public partial class KB_s_TryIt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ButtonEncrypt_Click(object sender, EventArgs e)
        {
            string input = TextBoxEncrypt.Text;
            string key = TextBoxKey.Text;
            
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            string result = proxy.EncryptString(input, key);

            LabelEncryptResult.Text = result;
        }

        protected void ButtonDecrypt_Click(object sender, EventArgs e)
        {
            string input = TextBoxDecrypt.Text;
            string key = TextBoxKey.Text;
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            string result = proxy.DecryptString(input, key);

            LabelDecryptResult.Text = result;
        }

        protected void ButtonUserLogin_Click(object sender, EventArgs e)
        {
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            bool result = proxy.AuthenticateUser(TextBoxUsername1.Text, TextBoxPassword1.Text);

            if (result)
            {
                LabelInvalidLogin1.Visible = false;
            }
            else
            {
                LabelInvalidLogin1.Visible = true;
            }
        }

        protected void ButtonStaffLogin_Click(object sender, EventArgs e)
        {
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            bool result = proxy.AuthenticateStaff(TextBoxUsername2.Text, TextBoxPassword2.Text);

            if (result)
            {
                LabelInvalidLogin2.Visible = false;
            }
            else
            {
                LabelInvalidLogin2.Visible = true;
            }
        }

        protected void ButtonGetRecipeData_Click(object sender, EventArgs e)
        {
            ReleaseKBServiceReference.KBServiceClient proxy = new ReleaseKBServiceReference.KBServiceClient();
            try
            {
                int index = Convert.ToInt32(TextBoxRecipeIndex.Text);
                string data = proxy.GetRecipeData(TextBoxRecipeUsername.Text, index);

                LabelRecipeDataResults.Text = data;

                HttpCookie cookie = new HttpCookie("RecipeBoxUser");
                cookie["Username"] = TextBoxRecipeUsername.Text;
                Response.Cookies.Add(cookie);
            }
            catch(Exception ex)
            {
                LabelRecipeDataResults.Text = ex.Message;
            }
        }
    }
}