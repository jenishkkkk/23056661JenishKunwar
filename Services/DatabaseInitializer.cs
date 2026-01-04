using Microsoft.EntityFrameworkCore;
using Dailyupdate.Data;

namespace Dailyupdate.Services
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(JournalContext context)
        {
            // Create database if it doesn't exist
            await context.Database.EnsureCreatedAsync();
            
            // Run any pending migrations
            if (context.Database.GetPendingMigrations().Any())
            {
                await context.Database.MigrateAsync();
            }
        }
    }
}
