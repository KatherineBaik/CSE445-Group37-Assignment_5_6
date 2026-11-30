using System;
using System.Web;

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
    }
}
