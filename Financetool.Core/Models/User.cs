using System.ComponentModel;
using System.Data.Common;
using System.Text.RegularExpressions;
using Financetool.Desktop.Views;
using Microsoft.AspNetCore.Identity;

namespace Financetool.Core.Models;

using Authorization;
using Session;

public class User
{
    private int _userId;
    private string _username;
    private string _name;
    private string _surname;
    private string _passwordHash = string.Empty;
    private static readonly PasswordHasher<User> _passwordHasher = new();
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
        private set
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
        private set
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
    
    private void SetPassword(string password)
    {
        if (!Regex.IsMatch(password, _regex_password)) throw new ArgumentException("Password is not valid.");
        _passwordHash = _passwordHasher.HashPassword(this, password);
    }

    public bool CheckPassword(string password)
    {
        if (string.IsNullOrEmpty(_passwordHash)) return false;

        var result = _passwordHasher.VerifyHashedPassword(this, _passwordHash, password);
        return result != PasswordVerificationResult.Failed;
    }

    public void ChangePassword(string oldpassword, string newpassword, string confirmpassword)
    {
        User currentUser = Session.CurrentUser;
        if (currentUser != null && (ReferenceEquals(this, currentUser) || (_userId != 0 && _userId == currentUser.UserId)))
        {
            if (newpassword != confirmpassword) throw new ArgumentException("The new password and the confirmation do not match.");
            if (!CheckPassword(oldpassword)) throw new ArgumentException("The old password is incorrect.");
            if (oldpassword == newpassword) throw new ArgumentException("The old password and the new password must not be the same.");

            SetPassword(newpassword);
            _needsNewPassword = false;
            Save();
        }
        else
        {
            throw new UnauthorizedAccessException("You do not have permission to change this password!");
        }
    }

    public void ResetPassword(string password)
    {
        User currentUser = Session.CurrentUser;
        if (currentUser != null && PermissionService.Can(currentUser, Permission.Manage, Resource.User))
        {
            SetPassword(password);
            _needsNewPassword = true;
            Save();
        }
        else
        {
            throw new UnauthorizedAccessException("You do not have permission to reset this password!");
        }
    }

    public void Create(
        string username,
        string password,
        string confirmpassword, 
        UserStatus status,
        Role role
    )
    {
        User currentUser = Session.CurrentUser;
        if (currentUser != null && PermissionService.Can(currentUser, Permission.Admin, Resource.User))
        {
            if (password != confirmpassword) throw new ArgumentException("The password and the confirmation do not match.");
            UserName =  username;
            SetPassword(password);
            _status = status;
            _role = role;
            
        }
        else
        {
            throw new UnauthorizedAccessException("You do not have permission to create a user!");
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