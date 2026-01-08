using Microsoft.Maui.Storage;
using System.Text.Json;

namespace Journal.Services
{
    public class Theme
    {
        public string Name { get; set; } = "Default";
        public string PrimaryColor { get; set; } = "#6366f1"; // Indigo 500
        public string SecondaryColor { get; set; } = "#ec4899"; // Pink 500
        public string BackgroundColor { get; set; } = "#f8fafc"; // Slate 50
        public string CardBackground { get; set; } = "#ffffff";
        public string TextColor { get; set; } = "#1e293b"; // Slate 800
        public bool IsDark { get; set; } = false;
    }

    public class ThemeService
    {
        private const string THEME_KEY = "UserTheme";
        public Theme CurrentTheme { get; private set; } = new Theme();
        public event Action? OnThemeChanged;

        public ThemeService()
        {
            LoadTheme();
        }

        public void SetTheme(Theme theme)
        {
            CurrentTheme = theme;
            SaveTheme();
            OnThemeChanged?.Invoke();
        }

        public void SetPreset(string presetName)
        {
            switch (presetName.ToLower())
            {
                case "ocean":
                    CurrentTheme = new Theme { Name = "Ocean", PrimaryColor = "#0077b6", SecondaryColor = "#023e8a", BackgroundColor="#f0f7fa" };
                    break;
                case "forest":
                    CurrentTheme = new Theme { Name = "Forest", PrimaryColor = "#2d6a4f", SecondaryColor = "#1b4332", BackgroundColor="#f0faf5" };
                    break;
                case "berry":
                    CurrentTheme = new Theme { Name = "Berry", PrimaryColor = "#d00000", SecondaryColor = "#9d0208", BackgroundColor="#fff0f3" };
                    break;
                case "sunset":
                    CurrentTheme = new Theme { Name = "Sunset", PrimaryColor = "#fb8500", SecondaryColor = "#e63946", BackgroundColor="#fff8e6" };
                    break;
                case "lavender":
                    CurrentTheme = new Theme { Name = "Lavender", PrimaryColor = "#7209b7", SecondaryColor = "#480ca8", BackgroundColor="#f8f7ff" };
                    break;
                case "dark":
                    CurrentTheme = new Theme 
                    { 
                        Name = "Dark", 
                        IsDark = true,
                        PrimaryColor = "#4cc9f0", 
                        SecondaryColor = "#3a0ca3", 
                        BackgroundColor = "#121212", 
                        CardBackground = "#1e1e1e", 
                        TextColor = "#e0e0e0"
                    };
                    break;
                default: // Default Blue
                    CurrentTheme = new Theme();
                    break;
            }
            SaveTheme();
            OnThemeChanged?.Invoke();
        }

        private void SaveTheme()
        {
            try
            {
                var json = JsonSerializer.Serialize(CurrentTheme);
                Preferences.Set(THEME_KEY, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save theme: {ex.Message}");
            }
        }

        private void LoadTheme()
        {
            try
            {
                if (Preferences.ContainsKey(THEME_KEY))
                {
                    var json = Preferences.Get(THEME_KEY, string.Empty);
                    if (!string.IsNullOrEmpty(json))
                    {
                        CurrentTheme = JsonSerializer.Deserialize<Theme>(json) ?? new Theme();
                    }
                }
            }
            catch
            {
                CurrentTheme = new Theme();
            }
        }
    }
}
