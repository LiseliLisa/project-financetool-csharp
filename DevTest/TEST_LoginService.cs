using System.Runtime.CompilerServices;
using System.Security.Authentication;
using Financetool.Core.Models;

namespace DevTest;

using Financetool.Core.Authorization;
using Financetool.Core.Models;

[TestClass]
public sealed class TEST_LoginService
{
    [TestMethod]
    public void Test_User_Null()
    {
        Assert.Throws<ArgumentNullException>(() => LoginService.Can(null));
    }
    
    [TestMethod]
    public void Test_User_Active()
    {
        User user = new User();
        user.Status = UserStatus.Active;
        
        Assert.IsTrue(LoginService.Can(user));
    }

    [TestMethod]
    public void Test_User_Inactive()
    {
        User user = new User();
        user.Status = UserStatus.Inactive;
        
        Assert.Throws<AuthenticationException>(() => LoginService.Can(user));
    }
    
    [TestMethod]
    public void Test_User_Blocked()
    {
        User user = new User();
        user.Status = UserStatus.Blocked;
        
        Assert.Throws<AuthenticationException>(() => LoginService.Can(user));
    }
    
    [TestMethod]
    public void Test_User_Deleted()
    {
        User user = new User();
        user.Status = UserStatus.Deleted;
        
        Assert.Throws<AuthenticationException>(() => LoginService.Can(user));
    }
}