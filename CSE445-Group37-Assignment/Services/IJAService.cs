using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace CSE445_Group37_Assignment.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IJAService
    {
        // Work by: Josh Azura
        [OperationContract] // Register user
        bool RegisterUser(string username, string encryptedPassword);

        // Work by: Josh Azura
        [OperationContract]
        bool AddOrEditRecipe(string username, string recipeName, string rating, string[] ingredientNames, string[] ingredientAmounts, string instruction);

        // Work by: Josh Azura
        [OperationContract]
        bool RemoveRecipe(string username, string recipeName);
    }
}
