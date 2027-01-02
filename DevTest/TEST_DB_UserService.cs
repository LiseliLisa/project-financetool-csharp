using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using Financetool.Core.Models;

namespace DevTest;

using Financetool.Core.Authorization;
using Financetool.Core.Models;
using Financetool.Core.Session;
using Financetool.Core.Database;

[TestClass]
public sealed class TEST_DB_UserService
{
    [TestMethod]
    public void Test_User_Found()
    {
        DB_UserService service = new DB_UserService();
        string username = service.GetUsername(0).Result.Username;
        Console.WriteLine(username);
    }
    [TestMethod]
    public void Test_DB_UserNotFound()
    {
        DB_UserService service = new DB_UserService();
        Assert.Throws<SqlNullValueException>(() => service.GetUsername(0));
    }
}