using System.Security.Authentication;

namespace Financetool.Core.Authorization;
using Models;

public static class LoginService
{
    public static bool Can(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));
        switch (user.Status)
        {
            case UserStatus.Blocked:
                throw new AuthenticationException("User is blocked");
            case UserStatus.Deleted:
                throw new AuthenticationException("User is deleted");
            case UserStatus.Inactive:
                throw new AuthenticationException("User is inactive");
            case UserStatus.Active:
                break;
            default:
                throw new AuthenticationException("User status couldn't be verified");
        }
        
        
        
        
        return false;
    }
}