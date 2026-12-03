using System.Runtime.CompilerServices;
using Financetool.Core.Models;

namespace DevTest;

using Financetool.Core.Authorization;
using Financetool.Core.Models;

[TestClass]
public sealed class TEST_Permission_Service
{
    [TestMethod]
    public void Test_Can_False()
    {
        User user = new User();
        user.Role = Role.Viewer;
        
        Assert.IsFalse(
            PermissionService.Can(user, Permission.Admin, Resource.User),
            "test"
            );
    }
    [TestMethod]
    public void Test_Can_True()
    {
        User user = new User();
        user.Role = Role.Admin;
        
        Assert.IsTrue(
            PermissionService.Can(user, Permission.Admin, Resource.User),
            "test"
            );
    }
}