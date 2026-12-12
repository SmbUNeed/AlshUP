using AlshUP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlshUP;

public static class Session
{
    private static User? _currentUser;
    public static User? CurrentUser { 
        get => _currentUser; 
        set
        {
            _currentUser = value;
            OnUserChanged?.Invoke(value);
        }
    }
    public static Action<User?>? OnUserChanged;
}
