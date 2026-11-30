using System;
using System.ServiceModel;
using System.Web;

namespace CSE445_Group37_Assignment
{
    // Work by: Dara
    // Creates service clients whose address is built from the current request
    // (e.g. http://localhost:52131/Services/X.svc locally, .../Page0/Services/X.svc on WebStrar),
    // so every page calls the services deployed with this app and they all share one Member.xml.
    public static class ServiceClients
    {
        public static CaptchaRef.CaptchaServiceClient Captcha()
        {
            return new CaptchaRef.CaptchaServiceClient(Binding(), Address("CaptchaService.svc"));
        }

        public static ReleaseKBServiceReference.KBServiceClient KB()
        {
            return new ReleaseKBServiceReference.KBServiceClient(Binding(), Address("KBService.svc"));
        }

        public static ReleaseJAServiceReference.JAServiceClient JA()
        {
            return new ReleaseJAServiceReference.JAServiceClient(Binding(), Address("JAService.svc"));
        }

        // No generated proxy for DAService: a channel built from the service's own contract
        // makes the same SOAP call over HTTP.
        public static Services.IDAService DA()
        {
            return new ChannelFactory<Services.IDAService>(Binding(), Address("DAService.svc")).CreateChannel();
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
