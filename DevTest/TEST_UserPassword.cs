using Financetool.Core.Models;
using Financetool.Core.Session;

namespace DevTest;

[TestClass]
[DoNotParallelize]
public sealed class TEST_UserPassword
{
    [TestCleanup]
    public void Cleanup()
    {
        Session.EndSession();
    }

    [TestMethod]
    public void Test_Reset_And_Change_Password()
    {
        User user = new User();
        user.Create( 
            "Admin", 
            "Admin123!",
            "Admin123!",
            UserStatus.Active,
            Role.Admin
        );
        Session.StartSession(user);
        user.ResetPassword("Temporary1!");
        Assert.IsTrue(user.NeedsNewPassword);
        Assert.IsTrue(user.CheckPassword("Temporary1!"));

        Session.StartSession(user);
        Assert.Throws<ArgumentException>(() => user.ChangePassword("Wrong1!", "Changed2!", "Changed2!"));
        Assert.Throws<ArgumentException>(() => user.ChangePassword("Temporary1!", "Temporary1!", "Temporary1!"));
        user.ChangePassword("Temporary1!", "Changed2!", "Changed2!");
        Assert.IsFalse(user.NeedsNewPassword);
        Assert.IsFalse(user.CheckPassword("Temporary1!"));
        Assert.IsTrue(user.CheckPassword("Changed2!"));
    }

    [TestMethod]
    public void Test_Unauthorized_Password_Changes()
    {
        User user = new User();
        user.Create( 
            "Admin", 
            "Admin123!",
            "Admin123!",
            UserStatus.Active,
            Role.Viewer
        );
        Session.EndSession();
        Assert.Throws<UnauthorizedAccessException>(() => user.ResetPassword("Temporary1!"));
        Session.StartSession(user);
        Assert.Throws<UnauthorizedAccessException>(() => user.ResetPassword("Temporary1!"));
        Assert.Throws<UnauthorizedAccessException>(() => user.ChangePassword("Temporary1!", "Changed2!", "Changed2!"));
    }
}
