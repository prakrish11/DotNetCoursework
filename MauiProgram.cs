using Microsoft.Extensions.Logging;
using Journal.Services;
using Journal.Models;

namespace Journal
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            
            // Register Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<JournalService>();
            builder.Services.AddSingleton<AnalyticsService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<ExportService>();
            builder.Services.AddSingleton<ThemeService>();
            builder.Services.AddSingleton<ToastService>();

            return builder.Build();
        }
    }
}
