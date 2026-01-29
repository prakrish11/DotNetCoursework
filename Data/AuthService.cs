using Microsoft.Maui.Storage;

namespace journal.Data;

public static class AuthService
{
    private const string LoggedKey = "user.logged";

    public static bool IsLoggedIn() => Preferences.Get(LoggedKey, false);
    public static void Login() => Preferences.Set(LoggedKey, true);
    public static void Logout()
    {
        Preferences.Set(LoggedKey, false);
    }
}
