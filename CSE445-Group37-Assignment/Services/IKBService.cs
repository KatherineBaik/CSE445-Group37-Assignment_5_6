using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Katherine Baik
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IKBService
    {
        
        [OperationContract]
        bool AuthenticateUser(string username, string password);

        [OperationContract]
        bool AuthenticateStaff(string username, string password);

        [OperationContract]
        string EncryptString(string input, string key);

        [OperationContract]
        string DecryptString(string input, string key);

        [OperationContract]
        string GetRecipeData(string username, int recipeID);
    }
}
