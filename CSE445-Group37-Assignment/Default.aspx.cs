using System;
using System.Web.UI;

namespace CSE445_Group37_Assignment
{
    // Work by: Dara
    // Public default page: app description, service directory and TryIt sections.
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Show which captcha service address this app is calling (built from this page's URL).
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            LabelServiceUrl.Text = client.Endpoint.Address.Uri.ToString();

            // Values saved by Global.asax
            LabelStartTime.Text = Application["StartTime"] + "";
            LabelVisitors.Text = Application["VisitorCount"] + "";
            LabelSessionStart.Text = Session["SessionStart"] + "";

            // Role attached by Global.asax Application_PostAuthenticateRequest
            LabelLogin.Text = !User.Identity.IsAuthenticated ? "not logged in"
                : Server.HtmlEncode(User.Identity.Name) + " (" + (User.IsInRole("Staff") ? "Staff" : "Member") + ")";
        }

        // TryIt 1: call GetCaptcha and show the token and image.
        protected void ButtonGetCaptcha_Click(object sender, EventArgs e)
        {
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            CaptchaRef.CaptchaResult result = client.GetCaptcha();

            TextBoxToken.Text = result.Token;
            ImageTest.ImageUrl = "data:image/png;base64," + result.ImageBase64;
            ImageTest.Visible = true;
            LabelVerifyResult.Text = "";
        }

        // TryIt 1: call VerifyCaptcha with whatever is in the token and answer boxes.
        protected void ButtonVerifyCaptcha_Click(object sender, EventArgs e)
        {
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            bool ok = client.VerifyCaptcha(TextBoxToken.Text.Trim(), TextBoxTestAnswer.Text);
            LabelVerifyResult.Text = ok.ToString();
        }

        // TryIt 2: call DAService.GetRecipeList for the typed username.
        protected void ButtonGetRecipeList_Click(object sender, EventArgs e)
        {
            Services.IDAService proxy = ServiceClients.DA();
            string[] names = proxy.GetRecipeList(TextBoxListUser.Text.Trim());
            ((System.ServiceModel.ICommunicationObject)proxy).Close();

            LabelRecipeList.Text = names.Length == 0 ? "(empty array)"
                : Server.HtmlEncode("[" + string.Join(", ", names) + "]");
        }
    }
}
