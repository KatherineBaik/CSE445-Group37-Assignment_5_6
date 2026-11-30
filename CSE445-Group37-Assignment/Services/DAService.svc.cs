using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Dara
    public class DAService : IDAService
    {
        public string[] GetRecipeList(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return new string[0];
            }

            // Read Member.xml (the permanent data store) and find this member.
            XDocument doc = XDocument.Load(HostingEnvironment.MapPath("~/Member.xml"));
            XElement member = doc.Root.Elements("Member")
                .FirstOrDefault(m => (string)m.Element("Username") == username);
            if (member == null)
            {
                return new string[0];
            }

            // One name per <Recipe>, in file order.
            return member.Descendants("Recipe")
                .Select(r => ((string)r.Element("Name") ?? "").Trim())
                .ToArray();
        }
    }
}
