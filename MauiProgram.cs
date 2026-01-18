using Microsoft.Extensions.Logging;
using Dailyupdate.Services;
using Microsoft.EntityFrameworkCore;

namespace Dailyupdate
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

            // Configure SQLite database
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
            builder.Services.AddDbContext<Dailyupdate.Data.JournalContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Register services
            builder.Services.AddScoped<ThemeService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<Dailyupdate.Services.JournalService>();
            builder.Services.AddScoped<Dailyupdate.Services.PdfExportService>();

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
