using System;
using System.Collections.Generic;
using System.IO;

namespace Lab1
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsBlocked { get; set; } = false;
        public bool PasswordRestrictionsEnabled { get; set; } = false;
        public bool IsAdmin { get; set; } = false;
        public bool IsFirstLogin { get; set; } = true;

        public User() { }

        public User(string username, string password, bool isAdmin = false)
        {
            Username = username;
            Password = password;
            IsAdmin = isAdmin;
            IsFirstLogin = string.IsNullOrEmpty(password);
        }
    }
}
