using System;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

namespace CSE445_Group37_Assignment
{
    // Work by: Dara
    // Global application events. Results are shown in the Global.asax TryIt on Default.aspx.
    public class Global : HttpApplication
    {
        // Runs once when the application starts.
        // Records the start time and sets the visitor counter to 0.
        protected void Application_Start(object sender, EventArgs e)
        {
            Application["StartTime"] = DateTime.Now;
            Application["VisitorCount"] = 0;
        }

        // Runs once for each new visitor (new session).
        // Adds 1 to the visitor counter.
        protected void Session_Start(object sender, EventArgs e)
        {
            // Store something in the session so ASP.NET keeps it.
            // Without this, an empty session is recreated on every request
            // and the counter would go up on every click.
            Session["SessionStart"] = DateTime.Now;

            Application.Lock();
            Application["VisitorCount"] = (int)Application["VisitorCount"] + 1;
            Application.UnLock();
        }

        // Runs on every request after Forms Security has read the login cookie.
        // The ticket's UserData holds the role ("Member" or "Staff"); turning it into a real role
        // lets the <authorization allow roles="..."> rules in Web.config protect the Member and Staff pages.
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            FormsIdentity identity = Context.User == null ? null : Context.User.Identity as FormsIdentity;
            if (identity != null && identity.IsAuthenticated)
            {
                Context.User = new GenericPrincipal(identity, new[] { identity.Ticket.UserData });
            }
        }

        // Logs a user in with Forms Security. Called by the login page after the password is checked.
        public static void SignIn(HttpResponse response, string username, string role)
        {
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1, username, DateTime.Now, DateTime.Now.Add(FormsAuthentication.Timeout), false, role);

            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
            cookie.HttpOnly = true;
            cookie.Path = FormsAuthentication.FormsCookiePath;
            response.Cookies.Add(cookie);
        }

        // The page a logged-in user belongs on: Staff page for staff, Member page for members.
        public static string HomePage(IPrincipal user)
        {
            return user.IsInRole("Staff") ? "~/Pages/StaffPage.aspx" : "~/Pages/UserPage.aspx";
        }
    }
}
