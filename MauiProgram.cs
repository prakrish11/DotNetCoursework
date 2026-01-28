using Microsoft.Extensions.Logging;
using journal.Data;
using System.IO;
using Microsoft.Maui.Storage;
using Microsoft.Extensions.DependencyInjection;
using SQLitePCL;

namespace journal;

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

        // SQLite: register database service with platform-safe file location
        builder.Services.AddSingleton(sp =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db3");
            return new JournalDatabase(dbPath);
        });

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();

		// Initialize SQLite batteries (ensures native library is loaded across platforms)
		Batteries_V2.Init();

		// Ensure database is initialized before UI uses it
		using (var scope = app.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<JournalDatabase>();
			db.InitializeAsync().GetAwaiter().GetResult();
		}

		return app;
	}
}
