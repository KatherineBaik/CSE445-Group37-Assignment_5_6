using System;
using System.ServiceModel;
using System.Web;

namespace CSE445_Group37_Assignment
{
    // Work by: Dara
    // Creates service clients whose address is built from the current request
    // (e.g. https://localhost:44360/Services/X.svc locally, .../Page0/Services/X.svc on WebStrar),
    // so the same code works in both places without editing Web.config.
    public static class ServiceClients
    {
        public static CaptchaRef.CaptchaServiceClient Captcha()
        {
            return new CaptchaRef.CaptchaServiceClient(Binding(), Address("CaptchaService.svc"));
        }

        private static BasicHttpBinding Binding()
        {
            // https needs transport security on the client side too.
            return HttpContext.Current.Request.IsSecureConnection
                ? new BasicHttpBinding(BasicHttpSecurityMode.Transport)
                : new BasicHttpBinding();
        }

        private static EndpointAddress Address(string svcFile)
        {
            Uri here = HttpContext.Current.Request.Url;
            return new EndpointAddress(new Uri(here, VirtualPathUtility.ToAbsolute("~/Services/" + svcFile)));
        }
    }
}
