namespace Financetool.Core.Authorization;
using Models;

public static class PermissionService
{
    public static bool Can(User user, Permission permission, Resource resource)
    {
        if (permission == Permission.None) return true;
        
        RolePermission.RoleMapping[user.Role].TryGetValue(resource, out var rolePermission);
        if (rolePermission.HasFlag(permission)) return true;
        
        
        return false;
    }
}