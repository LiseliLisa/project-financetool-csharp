using System.ComponentModel;
using System.Data.Common;
using System.Text.RegularExpressions;
using Financetool.Desktop.Views;
using System.Security.Cryptography;
using System.Text;

namespace Financetool.Core.Models;

using Authorization;
using Session;

public class User
{
    private int _userId;
    private string _username;
    private string _name;
    private string _surname;
    private string _password;
    private UserStatus _status;
    private Role _role;
    
    private bool _needsNewPassword = false;

    private readonly string _regex_password = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$";

    public int UserId
    {
        get => _userId;
        private set;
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
    public string Name 
    { 
        get => _name;
        set
        {
            if (value.GetType() == typeof(string))
            {
                if (value.Length >= 2 && value.Length <= 20)
                {
                    _name = value;
                }
                else
                {
                    throw new ArgumentException($"Name {value} is not valid.");
                }
            }
            else
            {
                throw new ArgumentException($"Name type {value.GetType()} is not supported.");
            }
        }
    }
    public string Surname 
    { 
        get => _surname;
        set
        {
            if (value.GetType() == typeof(string))
            {
                if (value.Length >= 2 && value.Length <= 20)
                {
                    _surname = value;
                }
                else
                {
                    throw new ArgumentException($"Surname {value} is not valid.");
                }
            }
            else
            {
                throw new ArgumentException($"Surname type {value.GetType()} is not supported.");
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

    public bool NeedsNewPassword
    {
        get => _needsNewPassword;
        private set;
    }
    
    public bool CheckPassword(string password)
    {
        byte[] data = Encoding.ASCII.GetBytes(password);
        data = new SHA256Managed().ComputeHash(data);
        String hash = Encoding.ASCII.GetString(data);
        
        //To-Do: Get Password from Database
        
        return hash == _password;
    }
    
    public void ChangePassword(string oldpassword, string newpassword, string confirmpassword)
    {
        if (_userId != Session.CurrentUser.UserId)
        {
            if (newpassword != confirmpassword) throw new ArgumentException("The new password and the confirmation do not match.");
            if (oldpassword == newpassword) throw new ArgumentException("The old password and the new password must not be the same.");
            if (!Regex.IsMatch(newpassword, _regex_password)) throw new ArgumentException("Password is not valid.");
            
            byte[] data = Encoding.ASCII.GetBytes(newpassword);
            data = new SHA256Managed().ComputeHash(data);
            String hash = Encoding.ASCII.GetString(data);
            _password = hash;
            Save(); 
        }
        else
        {
            throw new UnauthorizedAccessException("You do not have permission to change this password!");
        }
    }

    public void ResetPassword(string password)
    {
        if (PermissionService.Can(Session.CurrentUser, Permission.Manage, Resource.User))
        {
            _password = password;
            _needsNewPassword = true;
            Save();
        }
    }
    
    public void Activate()
    {
        if (PermissionService.Can(Session.CurrentUser, Permission.Manage, Resource.User))
        {
            if (_status == UserStatus.Active) throw new InvalidOperationException("User is already active!");
            _status = UserStatus.Active;
            Save();
        }
        else
        {
            throw new UnauthorizedAccessException(
                "You do not have permission to activate a user."
            );
        }
    }
    
    public void Block()
    {
        if (PermissionService.Can(Session.CurrentUser, Permission.Manage, Resource.User))
        {
            if (Session.CurrentUser.UserId == _userId) throw new InvalidOperationException("You cannot block yourself!");
            switch (_status)
            {
                case UserStatus.Active or UserStatus.Inactive:
                {
                    _status = UserStatus.Blocked;
                    Save();
                    break;
                }
                case UserStatus.Blocked: throw new InvalidOperationException("User is already blocked!");
                case UserStatus.Deleted: throw new InvalidOperationException("Cannot block a deleted user!");
                default:
                {
                    _status = UserStatus.Blocked;
                    throw new InvalidEnumArgumentException(
                        $"User status is not valid! {_username} is now blocked!"
                    );
                }
            }
        }
        else
        {
            throw new UnauthorizedAccessException(
                "You do not have permission to block a user"
            );
        }
    }
    
    public void Delete()
    {
        if (PermissionService.Can(Session.CurrentUser, Permission.Admin, Resource.User))
        {
            if (Session.CurrentUser.UserId == _userId) throw new InvalidOperationException("You cannot delete yourself!");
            if (_status == UserStatus.Deleted) throw new InvalidOperationException("User is already deleted!");
            
            _status = UserStatus.Deleted;
            Save();
        }
        else
        {
            throw new UnauthorizedAccessException(
                "You do not have permission to delete a user."
            );
        }
    }

    private void Save()
    {
        
    }
}