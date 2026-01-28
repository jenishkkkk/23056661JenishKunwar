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
                    new Models.Tag { Name = "Health", Color = "#FFEEAD" },
                    new Models.Tag { Name = "Travel", Color = "#D4A5A5" },
                    new Models.Tag { Name = "Food", Color = "#FF9F43" },
                    new Models.Tag { Name = "Family", Color = "#54A0FF" },
                    new Models.Tag { Name = "Friends", Color = "#5F27CD" },
                    new Models.Tag { Name = "Fitness", Color = "#FF6B6B" },
                    new Models.Tag { Name = "Finance", Color = "#1DD1A1" },
                    new Models.Tag { Name = "Learning", Color = "#FEA47F" },
                    new Models.Tag { Name = "Music", Color = "#2E86DE" },
                    new Models.Tag { Name = "Movies", Color = "#EE5253" },
                    new Models.Tag { Name = "Books", Color = "#0ABDE3" },
                    new Models.Tag { Name = "Nature", Color = "#10AC84" },
                    new Models.Tag { Name = "Gaming", Color = "#C8D6E5" },
                    new Models.Tag { Name = "Photography", Color = "#8395A7" },
                    new Models.Tag { Name = "Coding", Color = "#222F3E" },
                    new Models.Tag { Name = "Projects", Color = "#576574" }
                };

                await context.Tags.AddRangeAsync(defaultTags);
                await context.SaveChangesAsync();
            }
        }
    }
}
