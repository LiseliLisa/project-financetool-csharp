using System.Runtime.CompilerServices;
using Financetool.Core.Models;

namespace DevTest;

using Financetool.Core.Authorization;
using Financetool.Core.Models;

[TestClass]
public sealed class TEST_PermissionService
{
    [TestMethod]
    public void Test_No_Permission()
    {
        User user = new User();
        user.Create( 
            "Admin", 
            "Admin123!",
            "Admin123!",
            UserStatus.Active,
            Role.Viewer
        );
        
        Assert.IsFalse(PermissionService.Can(user, Permission.Admin, Resource.User));
    }
    [TestMethod]
    public void Test_Permission_Granted()
    {
        User user = new User();
        user.Create( 
            "Admin", 
            "Admin123!",
            "Admin123!",
            UserStatus.Active,
            Role.Admin
        );
        
        Assert.IsTrue(PermissionService.Can(user, Permission.Manage, Resource.BankAccount));
    }

    [TestMethod]
    public void Test_Permission_None()
    {
        User user = new User();
        user.Create( 
            "Admin", 
            "Admin123!",
            "Admin123!",
            UserStatus.Active,
            Role.Member
        );
        Assert.IsTrue(PermissionService.Can(user, Permission.None, Resource.BankAccount));
    }
    
    [TestMethod]
    public void Test_User_Null()
    {
        Assert.Throws<NullReferenceException>(() => PermissionService.Can(null, Permission.Admin, Resource.User));
    }
}