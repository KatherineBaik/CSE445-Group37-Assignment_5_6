using System;
using System.Web.UI;

namespace CSE445_Group37_Assignment.Controls
{
    // Work by: Dara
    // User control that shows a captcha from CaptchaService and verifies the answer.
    // To use on any page:
    //   <%@ Register Src="~/Pages/Controls/CaptchaControl.ascx" TagPrefix="uc" TagName="Captcha" %>
    //   <uc:Captcha ID="Captcha1" runat="server" />
    // Then check Captcha1.IsVerified before accepting the form (e.g. on sign up).
    public partial class CaptchaControl : UserControl
    {
        // True after the user has typed the correct characters.
        public bool IsVerified
        {
            get { return ViewState["Verified"] != null && (bool)ViewState["Verified"]; }
            private set { ViewState["Verified"] = value; }
        }

        // Token of the captcha currently shown. Kept in ViewState between postbacks.
        private string Token
        {
            get { return (string)ViewState["Token"]; }
            set { ViewState["Token"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // First time the page loads: get a captcha.
            if (!IsPostBack)
            {
                LoadNewCaptcha();
            }
        }

        protected void ButtonNew_Click(object sender, EventArgs e)
        {
            LoadNewCaptcha();
            LabelResult.Text = "";
        }

        protected void ButtonVerify_Click(object sender, EventArgs e)
        {
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            IsVerified = client.VerifyCaptcha(Token, TextBoxAnswer.Text);

            LabelResult.Text = IsVerified ? "Correct" : "Wrong, try the new image";

            // Each captcha can only be checked once, so show a new one if wrong.
            if (!IsVerified)
            {
                LoadNewCaptcha();
            }
        }

        // Calls GetCaptcha on the service and shows the image.
        private void LoadNewCaptcha()
        {
            CaptchaRef.CaptchaServiceClient client = ServiceClients.Captcha();
            CaptchaRef.CaptchaResult result = client.GetCaptcha();

            Token = result.Token;
            ImageCaptcha.ImageUrl = "data:image/png;base64," + result.ImageBase64;
            TextBoxAnswer.Text = "";
            IsVerified = false;
        }
    }
}
