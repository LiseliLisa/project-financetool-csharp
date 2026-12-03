namespace Financetool.Core.Models;

public class RolePermission
{
    public static readonly Dictionary<
        Role,Dictionary<Resource, Permission>> 
    RoleMapping = new()
    {
        [Role.Viewer] = new()
        {
            [Resource.BankAccount] = Permission.Read,
            [Resource.Budget] = Permission.Read,
            [Resource.Transaction] = Permission.Read,
            [Resource.User] = Permission.None,
            [Resource.System] = Permission.None,
        },
        [Role.Member] = new()
        {
            [Resource.BankAccount] = Permission.Read,
            [Resource.Budget] = Permission.Read | Permission.Read,
            [Resource.Transaction] = Permission.Read | Permission.Write,
            [Resource.User] = Permission.Read,
            [Resource.System] = Permission.None,
        },
        [Role.SeniorMember] = new()
        {
            [Resource.BankAccount] = Permission.Read | Permission.Write,
            [Resource.Budget] = Permission.Read | Permission.Write,
            [Resource.Transaction] = Permission.Read | Permission.Write,
            [Resource.User] = Permission.Read,
            [Resource.System] = Permission.None,
        },
        [Role.Manger] = new()
        {
            [Resource.BankAccount] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.Budget] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.Transaction] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.User] = Permission.Read | Permission.Write,
            [Resource.System] = Permission.Read,
        },
        [Role.PowerUser] = new()
        {
            [Resource.BankAccount] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.Budget] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.Transaction] = Permission.Read | Permission.Write | Permission.Manage,
            [Resource.User] = Permission.Read | Permission.Write  | Permission.Manage,
            [Resource.System] = Permission.Read | Permission.Write,
        },
        [Role.Admin] = new()
        {
            [Resource.BankAccount] = Permission.Read | Permission.Write | Permission.Manage | Permission.Admin,
            [Resource.Budget] = Permission.Read | Permission.Write | Permission.Manage | Permission.Admin,
            [Resource.Transaction] = Permission.Read | Permission.Write | Permission.Manage | Permission.Admin,
            [Resource.User] = Permission.Read | Permission.Write | Permission.Manage | Permission.Admin,
            [Resource.System] = Permission.Read | Permission.Write | Permission.Manage | Permission.Admin,
        }
    };
}