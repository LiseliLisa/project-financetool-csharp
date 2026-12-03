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
            if (value.GetType() == typeof(string))
            {
                if (value.Length >= 2 && value.Length <= 20)
                {
                    _username = value;
                }
                else
                {
                    throw new ArgumentException($"Username {value} is not valid.");
                }
            }
            else
            {
                throw new ArgumentException($"Username type {value.GetType()} is not supported.");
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
            else
            {
                throw new ArgumentException($"Status type {value.GetType()} is not supported.");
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
            else
            {
                throw new ArgumentException($"Role type {value.GetType()} is not supported.");
            }
        }
    }
}