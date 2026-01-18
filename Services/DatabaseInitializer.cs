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

            // Seed default tags
            if (!await context.Tags.AnyAsync())
            {
                var defaultTags = new[]
                {
                    new Models.Tag { Name = "Personal", Color = "#FF6B6B" },
                    new Models.Tag { Name = "Work", Color = "#4ECDC4" },
                    new Models.Tag { Name = "Ideas", Color = "#45B7D1" },
                    new Models.Tag { Name = "Gratitude", Color = "#96CEB4" },
                    new Models.Tag { Name = "Health", Color = "#FFEEAD" }
                };

                await context.Tags.AddRangeAsync(defaultTags);
                await context.SaveChangesAsync();
            }
        }
    }
}
