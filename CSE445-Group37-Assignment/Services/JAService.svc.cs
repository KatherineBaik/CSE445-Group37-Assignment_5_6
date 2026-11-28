using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Web.Hosting;
using System.Xml.Linq;

namespace CSE445_Group37_Assignment.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class JAService : IJAService
    {
        // Work by: Josh Azura
        private static readonly Dictionary<string, string> Users = new Dictionary<string, string>();
        public bool RegisterUser(string username, string encryptedPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(encryptedPassword))
            {
                return false;
            }
            if (Users.ContainsKey(username))
            {
                return false;
            }
            // It hands the job to the service and acts on the answer.
            Users[username] = encryptedPassword;
            return true;
        }

        public bool AddOrEditRecipe(string username, string recipeName, string rating, string[] ingredientNames, string[] ingredientAmounts, string instruction)
        {
            // 2: This validates
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(recipeName)) return false;
            if (ingredientNames== null || ingredientAmounts == null || ingredientNames.Length != ingredientAmounts.Length) return false;

            // 3: This load the file
            string path = HostingEnvironment.MapPath("~/Member.xml");
            XDocument doc = XDocument.Load(path);

            // 4: This finds the Member
            XElement MemberEl = doc.Root.Elements("Member")
                .FirstOrDefault(o => (string)o.Element("Username") == username);
            if (MemberEl == null) return false;

            // 5: This gets the list and it create when missing
            XElement list = MemberEl.Element("Recipes");
            if (list == null) { list = new XElement("Recipes"); MemberEl.Add(list); }

            // 6: This remove the old item if it exists (the "edit").
            list.Elements("Recipe")
                .FirstOrDefault(i => (string)i.Element("Name") == recipeName)
                ?.Remove();

            // 7: This build the parts.
            XElement parts = new XElement("Ingredients");
            for (int i = 0; i < ingredientNames.Length; i++)
                parts.Add(new XElement("Ingredient", new XAttribute("amount", ingredientAmounts[i]), ingredientNames[i]));

            // 8: This add the new item.
            list.Add(new XElement("Recipe",
                new XElement("Name", recipeName),
                new XElement("Rating", rating ?? ""),
                parts,
                new XElement("Instructions", instruction ?? "")));

            // 9: This saves and return.
            doc.Save(path);
            return true;
        }

        public bool RemoveRecipe(string username, string recipeName)
        {
            // 1: validate
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(recipeName)) return false;

            // 2: load the file
            string path = HostingEnvironment.MapPath("~/Member.xml");
            XDocument doc = XDocument.Load(path);

            // 3: find the member
            XElement memberEl = doc.Root.Elements("Member")
                .FirstOrDefault(o => (string)o.Element("Username") == username);
            if (memberEl == null) return false;

            // 4: get the list (don't create it, since there's nothing to remove)
            XElement list = memberEl.Element("Recipes");
            if (list == null) return false;

            // 5: find the item
            XElement recipe = list.Elements("Recipe")
                .FirstOrDefault(i => (string)i.Element("Name") == recipeName);
            if (recipe == null) return false;

            // 6: remove, save, and return
            recipe.Remove();
            doc.Save(path);
            return true;
        }
    }
}
