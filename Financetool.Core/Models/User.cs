using System.ComponentModel;
using Financetool.Desktop.Views;

namespace Financetool.Core.Models;

using Authorization;
using Session;

public class User
{
    private int _userId;
    private string _username;
    private UserStatus _status;
    private Role _role;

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

    public void Activate()
    {
        if (PermissionService.Can(Session.CurrentUser, Permission.Manage, Resource.User))
        {
            if (_status == UserStatus.Active) throw new InvalidOperationException("User is already active!");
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
                case UserStatus.Active or UserStatus.Inactive: _status = UserStatus.Blocked; break;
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
        }
        else
        {
            throw new UnauthorizedAccessException(
                "You do not have permission to delete a user."
            );
        }
    }
}