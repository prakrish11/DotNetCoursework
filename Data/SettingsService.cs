using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;

namespace journal.Data;

public static class SettingsService
{
    private const string NameKey = "user.name";
    private const string ThemeDarkKey = "user.theme.dark";
    private const string PinSaltKey = "user.pin.salt";
    private const string PinHashKey = "user.pin.hash";

    // Raised when settings change so UI can refresh
    public static event Action? Changed;

    public static string GetName() => Preferences.Get(NameKey, string.Empty);
    public static void SetName(string name)
    {
        Preferences.Set(NameKey, name ?? string.Empty);
        Changed?.Invoke();
    }

    public static bool GetIsDark() => Preferences.Get(ThemeDarkKey, false);
    public static void SetIsDark(bool isDark)
    {
        Preferences.Set(ThemeDarkKey, isDark);
        Changed?.Invoke();
    }

    public static void SetPin(string pin)
    {
        if (string.IsNullOrEmpty(pin))
        {
            // clear pin
            Preferences.Remove(PinSaltKey);
            Preferences.Remove(PinHashKey);
            return;
        }
        var salt = Guid.NewGuid().ToString("N");
        var hash = Hash(pin, salt);
        Preferences.Set(PinSaltKey, salt);
        Preferences.Set(PinHashKey, hash);
    }

    public static bool VerifyPin(string pin)
    {
        var salt = Preferences.Get(PinSaltKey, string.Empty);
        var stored = Preferences.Get(PinHashKey, string.Empty);
        if (string.IsNullOrEmpty(salt) || string.IsNullOrEmpty(stored)) return false;
        return Hash(pin, salt) == stored;
    }

    public static bool HasPin()
    {
        var salt = Preferences.Get(PinSaltKey, string.Empty);
        var stored = Preferences.Get(PinHashKey, string.Empty);
        return !string.IsNullOrEmpty(salt) && !string.IsNullOrEmpty(stored);
    }

    private static string Hash(string value, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(value + ":" + salt);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
