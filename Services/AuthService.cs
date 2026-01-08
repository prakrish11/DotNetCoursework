using Microsoft.Maui.Storage;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Journal.Services
{
    public class AuthService
    {
        private const string PIN_KEY = "UserPinHash";
        private const string USE_PASSWORD_KEY = "UsePasswordProtection";

        public bool IsProtectionEnabled => Preferences.ContainsKey(PIN_KEY);

        public async Task SetPinAsync(string pin)
        {
            string hash = HashPin(pin);
            Preferences.Set(PIN_KEY, hash);
            await Task.CompletedTask;
        }

        public bool ValidatePin(string pin)
        {
            if (!Preferences.ContainsKey(PIN_KEY)) return true;
            string storedHash = Preferences.Get(PIN_KEY, string.Empty);
            return storedHash == HashPin(pin);
        }

        public void RemoveProtection()
        {
            Preferences.Remove(PIN_KEY);
        }

        private string HashPin(string pin)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(pin);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
