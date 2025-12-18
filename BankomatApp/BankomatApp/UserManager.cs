using System.IO;
using System.Text.Json;

namespace BankomatApp
{
    public class UserManager
    {
        private static readonly string UsersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
        private Dictionary<string, UserData> _users = new();

        public UserManager()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFilePath))
                {
                    string json = File.ReadAllText(UsersFilePath);
                    _users = JsonSerializer.Deserialize<Dictionary<string, UserData>>(json) ?? new();
                }
            }
            catch
            {
                _users = new();
            }
        }

        private void SaveUsers()
        {
            try
            {
                string json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"?????? ??? ?????????? ??????: {ex.Message}");
            }
        }

        public bool Login(string pin)
        {
            if (string.IsNullOrEmpty(pin) || pin.Length != 6 || !pin.All(char.IsDigit))
            {
                return false;
            }
            return _users.ContainsKey(pin);
        }

        public bool Register(string pin)
        {
            if (string.IsNullOrEmpty(pin) || pin.Length != 6 || !pin.All(char.IsDigit))
            {
                return false;
            }

            if (_users.ContainsKey(pin))
            {
                return false;
            }

            _users[pin] = new UserData(pin, 0);
            SaveUsers();
            return true;
        }

        public decimal GetBalance(string pin)
        {
            if (_users.TryGetValue(pin, out var user))
            {
                return user.Balance;
            }
            return 0;
        }

        public bool Deposit(string pin, decimal amount)
        {
            if (amount <= 0 || !_users.TryGetValue(pin, out var user))
            {
                return false;
            }

            user.Balance += amount;
            SaveUsers();
            return true;
        }

        public bool Withdraw(string pin, decimal amount)
        {
            if (amount <= 0 || !_users.TryGetValue(pin, out var user))
            {
                return false;
            }

            if (user.Balance < amount)
            {
                return false;
            }

            user.Balance -= amount;
            SaveUsers();
            return true;
        }
    }
}
