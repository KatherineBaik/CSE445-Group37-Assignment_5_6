using System.Runtime.Serialization;
using System.ServiceModel;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Dara
    // Captcha service used by the sign-up page.
    // 1. Call GetCaptcha() to get a token and an image of a random code.
    // 2. Show the image to the user.
    // 3. Call VerifyCaptcha(token, whatTheUserTyped) to check the answer.
    [ServiceContract]
    public interface ICaptchaService
    {
        // Creates a new captcha. Returns a token and a PNG image (base64 string).
        [OperationContract]
        CaptchaResult GetCaptcha();

        // Checks the user's answer for the given token.
        // Returns true if correct. Each token can only be checked once.
        [OperationContract]
        bool VerifyCaptcha(string token, string answer);
    }

    // What GetCaptcha() returns.
    // Namespace pinned to the A5 value so the CaptchaRef proxy keeps matching after the move.
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/CaptchaService")]
    public class CaptchaResult
    {
        // ID that identifies this captcha. Send it back to VerifyCaptcha.
        [DataMember]
        public string Token { get; set; }

        // PNG image as a base64 string.
        // Show it in a page with: <img src="data:image/png;base64,{ImageBase64}" />
        [DataMember]
        public string ImageBase64 { get; set; }
    }
}
