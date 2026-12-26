using System.Runtime.CompilerServices;
using System.Security.Authentication;
using Financetool.Core.Models;

namespace DevTest;

using Financetool.Core.Authorization;
using Financetool.Core.Models;
using Financetool.Core.Session;

[TestClass]
public sealed class TEST_Session
{
    [TestMethod]
    public void Test_Session()
    {
        Assert.IsFalse(Session.IsInitialized);
        Console.WriteLine($"Session IsInitialized: {Session.IsInitialized}");
        Assert.IsNull(Session.CurrentUser);
        Console.WriteLine($"Session Current User: {Session.CurrentUser == null}");
    }
   
}