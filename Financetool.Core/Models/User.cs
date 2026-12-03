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
        set
        {
            if (value.GetType() == typeof(string) && value.Length <= 20 && value.Length >= 2)
            {
                _username = value;
            }
        }
    }

    public UserStatus Status
    {
        get => _status;
        set
        {
            if (value.GetType() == typeof(UserStatus))
            {
                _status = value;
            }
        }
    }

    public Role Role
    {
        get => _role; 
        set
        {
            if (value.GetType() == typeof(Role))
            {
                _role = value;
            }
        }
    }
}