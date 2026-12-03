namespace Financetool.Core.Models;

public class User
{
    private int _userId;
    private string _username;
    private UserStatus _status;
    private Role _role;

    public int UserId
    {
        get => _userId;
    }
    public string UserName 
    { 
        get => _username; 
        set; 
    }

    public UserStatus Status
    {
        get => _status; 
        set;
    }

    public Role Role
    {
        get => _role; 
        set;
    }
}