namespace Financetool.Core.Models;

[Flags]
public enum Permission
{
    None = 0,
    Read = 1,
    Write = 2,
    Manage = 4,
    Admin = 8,
}