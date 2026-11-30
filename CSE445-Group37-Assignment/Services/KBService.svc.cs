using CSE445_KBUtilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.XPath;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Katherine Baik
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class KBService : IKBService
    {
        private const string secretKey = "YAHAHA";

        // If the username and password match up with the database, returns session cookie
        // If not, returns empty string
        public bool AuthenticateUser(string username, string password)
        {
            if(username == null || password == null) return false;
            
            // encrypt the password
            string encryptedPassword = KBUtilities.EncryptString(password, secretKey);

            // search for member, check username and password
            XPathDocument dx = new XPathDocument(AppDomain.CurrentDomain.BaseDirectory + "/Member.xml");
            XPathNavigator nav = dx.CreateNavigator();
            XPathNodeIterator iter = nav.Select("//Member");

            while (iter.MoveNext())
            {
                iter.Current.MoveToFirstChild();
                string usernameData = iter.Current.Value;
                iter.Current.MoveToNext();
                string passwordData = iter.Current.Value;
                iter.Current.MoveToParent();

                if (usernameData == username && passwordData == encryptedPassword)
                {
                    return true;
                }
            }

            return false;
        }

        // If the username and password match up with the database, returns session cookie
        // If not, returns empty string
        public bool AuthenticateStaff(string username, string password)
        {
            if (username == null || password == null) return false;

            // encrypt the password
            string encryptedPassword = KBUtilities.EncryptString(password, secretKey);

            // search for member, check username and password
            XPathDocument dx = new XPathDocument(AppDomain.CurrentDomain.BaseDirectory + "/Staff.xml");
            XPathNavigator nav = dx.CreateNavigator();
            XPathNodeIterator iter = nav.Select("//Member");

            while (iter.MoveNext())
            {
                iter.Current.MoveToFirstChild();
                string usernameData = iter.Current.Value;
                iter.Current.MoveToNext();
                string passwordData = iter.Current.Value;
                iter.Current.MoveToParent();

                if (usernameData == username && passwordData == encryptedPassword)
                {
                    return true;
                }
            }

            return false;
        }

        // Service to expose DLL functions
        public string EncryptString(string input, string key)
        {
            return KBUtilities.EncryptString(input, key);
        }

        // Service to expose DLL functions
        public string DecryptString(string input, string key)
        {
            return KBUtilities.DecryptString(input, key);
        }

        // Given a username and a recipe ID, returns the data as a string
        // if not found, returns empty string
        public string GetRecipeData(string username, int recipeIndex)
        {
            try
            {
                XPathDocument dx = new XPathDocument(AppDomain.CurrentDomain.BaseDirectory + "/Member.xml");
                XPathNavigator nav = dx.CreateNavigator();
                XPathNodeIterator iter = nav.Select("//Member");

                while (iter.MoveNext())
                {
                    // loop until you find the right username
                    iter.Current.MoveToFirstChild();
                    string val = iter.Current.Value; // username data
                    iter.Current.MoveToParent();

                    if (val == username)
                    {
                        // get recipe data
                        return GetRecipeData(iter, recipeIndex);
                    }
                } 
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return "";
        }

        // helper to get recipe data
        // iter should be on Member node
        private string GetRecipeData(XPathNodeIterator iter, int recipeIndex)
        {
            XPathNodeIterator recipeIter = iter.Current.Select(".//Recipe");
            recipeIter.MoveNext();

            // loop until index
            for (int i = 0; i < recipeIndex && i < recipeIter.Count; i++)
            {
                recipeIter.MoveNext();
            }

            // get recipe data as a formatted string
            recipeIter.Current.MoveToFirstChild(); // on name node
            string name = recipeIter.Current.Value;

            recipeIter.Current.MoveToNext(); // on rating node
            string rating = recipeIter.Current.Value;

            recipeIter.Current.MoveToNext(); // on ingredients node
            string ingredients = GetIngredientsData(recipeIter);

            recipeIter.Current.MoveToNext(); // on instructions node?
            string instructions = recipeIter.Current.Value;

            return $"{name};{rating};{ingredients};{instructions};";
        }

        // helper to get ingredients list
        // iter should be on Ingredients node
        private string GetIngredientsData(XPathNodeIterator iter)
        {
            XPathNodeIterator ingredientIter = iter.Current.Select(".//Ingredient");
            string ingredients = "[";

            // loop through ingredients
            while (ingredientIter.MoveNext())
            {
                ingredientIter.Current.MoveToFirstAttribute();
                string amount = ingredientIter.Current.Value;

                ingredientIter.Current.MoveToParent();
                string name = ingredientIter.Current.Value;

                ingredients += $"{name},{amount};";
                ingredientIter.Current.MoveToParent();
            }

            return ingredients + "]";
        }

        //UserAccounts["user1"] = KBUtilities.EncryptString("password", secretKey);
        //UserAccounts["user2"] = KBUtilities.EncryptString("ilikechickennuggets", secretKey);
        //UserAccounts["user3"] = KBUtilities.EncryptString("abc123", secretKey);

        //StaffAccounts["TA"] = KBUtilities.EncryptString("Cse445!", secretKey);
    }
}
