using System.ServiceModel;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Dara
    // Recipe list service used by the member page (UserPage.aspx).
    [ServiceContract]
    public interface IDAService
    {
        // Returns the names of the member's recipes, in the same order as in Member.xml,
        // so the position of a name is the recipe index used by KBService.GetRecipeData.
        // Returns an empty array if the user is not found.
        [OperationContract]
        string[] GetRecipeList(string username);
    }
}
