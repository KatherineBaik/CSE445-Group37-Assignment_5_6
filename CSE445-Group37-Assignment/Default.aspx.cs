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
            // Show which captcha service address this app is calling (set in Web.config).
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            LabelServiceUrl.Text = client.Endpoint.Address.Uri.ToString();

            // Values saved by Global.asax
            LabelStartTime.Text = Application["StartTime"] + "";
            LabelVisitors.Text = Application["VisitorCount"] + "";
            LabelSessionStart.Text = Session["SessionStart"] + "";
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
    }
}
