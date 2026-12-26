using Financetool.Core.Models;

namespace Financetool.Core.Session;

public static class Session
{
    private static bool _isInitialized;
    private static User _currentUser = null;
    public static User CurrentUser
    {
        get => _currentUser;
        private set;
    }

    public static bool IsInitialized
    {
        get => _isInitialized;
        private set;
    }
    
    public static void StartSession(User user)
    {
        _currentUser = user;
        _isInitialized = true;
    }

    public static void EndSession()
    {
        _currentUser = null;
        _isInitialized = false;
    }
}