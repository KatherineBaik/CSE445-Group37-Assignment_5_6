using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Xml.Linq;
using CSE445_KBUtilities;

namespace CSE445_Group37_Assignment.Pages
{
    // Work by: Dara
    // Staff page: lists members from Member.xml, resets passwords and deletes accounts.
    // Access is limited to the "Staff" role by Web.config, so these actions are done here
    // rather than in a public web service that anyone could call.
    public partial class StaffPage : Page
    {
        private const string secretKey = "YAHAHA"; // must match KBService and RegisterPage

        private string MemberFile
        {
            get { return Server.MapPath("~/Member.xml"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            LabelStaffName.Text = Server.HtmlEncode(User.Identity.Name);
            if (!IsPostBack)
            {
                LoadMembers();
            }
        }

        // Reads Member.xml and shows every member in the table and in the drop-down list.
        private void LoadMembers()
        {
            XDocument doc = XDocument.Load(MemberFile);
            var rows = doc.Root.Elements("Member").Select(m => new
            {
                Username = (string)m.Element("Username"),
                EncryptedPassword = (string)m.Element("Password"),
                Recipes = m.Descendants("Recipe").Count()
            }).ToList();

            GridViewMembers.DataSource = rows;
            GridViewMembers.DataBind();
            DropDownListMembers.DataSource = rows.Select(r => r.Username);
            DropDownListMembers.DataBind();
        }

        private static XElement FindMember(XDocument doc, string username)
        {
            return doc.Root.Elements("Member").FirstOrDefault(m => (string)m.Element("Username") == username);
        }

        protected void ButtonChangePassword_Click(object sender, EventArgs e)
        {
            string username = DropDownListMembers.SelectedValue;
            string password = TextBoxNewPassword.Text;
            if (string.IsNullOrEmpty(username) || password.Length == 0)
            {
                LabelResult.Text = "Pick a member and type a new password.";
                return;
            }

            XDocument doc = XDocument.Load(MemberFile);
            XElement member = FindMember(doc, username);
            if (member == null)
            {
                LabelResult.Text = "Member not found.";
                return;
            }

            // Encrypted locally with the team DLL, so the clear password is never stored or sent to a service.
            member.SetElementValue("Password", KBUtilities.EncryptString(password, secretKey));
            doc.Save(MemberFile);

            LabelResult.Text = "Password reset for " + Server.HtmlEncode(username) + ".";
            LoadMembers();
        }

        protected void ButtonDelete_Click(object sender, EventArgs e)
        {
            string username = DropDownListMembers.SelectedValue;
            XDocument doc = XDocument.Load(MemberFile);
            XElement member = FindMember(doc, username);
            if (member == null)
            {
                LabelResult.Text = "Member not found.";
                return;
            }

            member.Remove();
            doc.Save(MemberFile);

            LabelResult.Text = "Deleted " + Server.HtmlEncode(username) + ".";
            LoadMembers();
        }

        protected void ButtonLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
