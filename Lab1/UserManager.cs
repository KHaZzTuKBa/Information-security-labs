using System.Text.Json;
using BCrypt.Net;

namespace Lab1
{
    public class UserManager
    {
        private const string UsersFileName = "users.json";
        private List<User> users;
        private User? currentUser;

        public UserManager()
        {
            users = new List<User>();
            LoadUsers();
        }

        public User? CurrentUser => currentUser;

        public bool IsAdminLoggedIn => currentUser?.IsAdmin == true;

        public void LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFileName))
                {
                    string json = File.ReadAllText(UsersFileName);
                    users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
                else
                {
                    // Создаем администратора по умолчанию
                    users = new List<User>
                    {
                        new User("ADMIN", "", true)
                    };
                    SaveUsers();
                }
            }
            catch
            {
                // В случае ошибки создаем администратора по умолчанию
                users = new List<User>
                {
                    new User("ADMIN", "", true)
                };
            }
        }

        public void SaveUsers()
        {
            try
            {
                string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFileName, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения данных: {ex.Message}");
            }
        }

        public bool AuthenticateUser(string username, string password)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return false;

            if (user.IsBlocked)
                return false;

            // Для пустого пароля (первый вход)
            if (string.IsNullOrEmpty(user.Password))
            {
                if (string.IsNullOrEmpty(password))
                {
                    currentUser = user;
                    return true;
                }
                return false;
            }

            // Проверяем хешированный пароль
            if (BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                currentUser = user;
                return true;
            }

            return false;
        }

        public User? GetUser(string username)
        {
            return users.FirstOrDefault(u => u.Username == username);
        }

        public List<User> GetAllUsers()
        {
            return new List<User>(users);
        }

        public bool AddUser(string username)
        {
            if (users.Any(u => u.Username == username))
                return false;

            users.Add(new User(username, "", false));
            SaveUsers();
            return true;
        }

        public bool BlockUser(string username)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null || user.IsAdmin)
                return false;

            user.IsBlocked = true;
            SaveUsers();
            return true;
        }

        public bool UnblockUser(string username)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return false;

            user.IsBlocked = false;
            SaveUsers();
            return true;
        }

        public bool SetPasswordRestrictions(string username, bool enabled)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return false;

            user.PasswordRestrictionsEnabled = enabled;
            SaveUsers();
            return true;
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return false;

            // Проверяем старый пароль (если он не пустой)
            if (!string.IsNullOrEmpty(user.Password))
            {
                if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.Password))
                    return false;
            }
            else
            {
                // Для пустого пароля проверяем, что старый пароль тоже пустой
                if (!string.IsNullOrEmpty(oldPassword))
                    return false;
            }

            // Хешируем новый пароль
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.IsFirstLogin = false;
            SaveUsers();
            return true;
        }

        public void Logout()
        {
            currentUser = null;
        }

        public bool ValidatePassword(string password, bool restrictionsEnabled)
        {
            if (!restrictionsEnabled)
                return true;

            // Проверяем наличие цифр и знаков препинания
            bool hasDigit = password.Any(char.IsDigit);
            bool hasPunctuation = password.Any(char.IsPunctuation);

            return hasDigit && hasPunctuation;
        }
    }
}
