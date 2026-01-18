using Microsoft.EntityFrameworkCore;
using Dailyupdate.Data;
using Dailyupdate.Models;

namespace Dailyupdate.Services
{
    public class JournalService
    {
        private readonly JournalContext _context;

        public JournalService(JournalContext context)
        {
            _context = context;
        }

        // Journal Entry CRUD Operations
        public async Task<JournalEntry> CreateEntryAsync(string title, string content, string? mood, List<string> tagNames)
        {
            var entry = new JournalEntry
            {
                Title = title,
                Content = content,
                Mood = mood,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };

            // Attach or create tags
            foreach (var tagName in tagNames)
            {
                var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
                if (tag == null)
                {
                    tag = new Tag { Name = tagName };
                    _context.Tags.Add(tag);
                }
                entry.Tags.Add(tag);
            }

            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<JournalEntry?> GetEntryByIdAsync(int id)
        {
            return await _context.JournalEntries
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<JournalEntry>> GetAllEntriesAsync()
        {
            return await _context.JournalEntries
                .Include(e => e.Tags)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<JournalEntry>> GetEntriesByDateAsync(DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.JournalEntries
                .Include(e => e.Tags)
                .Where(e => e.CreatedDate >= startOfDay && e.CreatedDate < endOfDay)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<Dictionary<DateTime, int>> GetEntriesCountByDateAsync(DateTime startDate, DateTime endDate)
        {
            var entries = await _context.JournalEntries
                .Where(e => e.CreatedDate >= startDate && e.CreatedDate < endDate)
                .ToListAsync();

            return entries
                .GroupBy(e => e.CreatedDate.Date)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<JournalEntry?> UpdateEntryAsync(int id, string title, string content, string? mood, List<string> tagNames)
        {
            var entry = await _context.JournalEntries
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entry == null)
                return null;

            entry.Title = title;
            entry.Content = content;
            entry.Mood = mood;
            entry.UpdatedDate = DateTime.Now;

            // Update tags
            entry.Tags.Clear();
            foreach (var tagName in tagNames)
            {
                var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
                if (tag == null)
                {
                    tag = new Tag { Name = tagName };
                    _context.Tags.Add(tag);
                }
                entry.Tags.Add(tag);
            }

            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<bool> DeleteEntryAsync(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry == null)
                return false;

            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }

        // Tag Management
        public async Task<List<Tag>> GetAllTagsAsync()
        {
            return await _context.Tags
                .Include(t => t.JournalEntries)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<Tag> CreateTagAsync(string name, string color)
        {
            var tag = new Tag { Name = name, Color = color };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<Tag?> UpdateTagAsync(int id, string name, string color)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
                return null;

            tag.Name = name;
            tag.Color = color;
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<bool> DeleteTagAsync(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null)
                return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }

        // Search and Filter
        public async Task<List<JournalEntry>> GetEntriesByTagAsync(string tagName)
        {
            return await _context.JournalEntries
                .Include(e => e.Tags)
                .Where(e => e.Tags.Any(t => t.Name == tagName))
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
        {
            return await _context.JournalEntries
                .Include(e => e.Tags)
                .Where(e => e.Title.Contains(searchTerm) || e.Content.Contains(searchTerm))
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        // Statistics
        public async Task<Dictionary<string, int>> GetMoodDistributionAsync()
        {
            var entries = await _context.JournalEntries
                .Where(e => e.Mood != null)
                .ToListAsync();

            return entries
                .GroupBy(e => e.Mood!)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<int> GetTotalEntriesCountAsync()
        {
            return await _context.JournalEntries.CountAsync();
        }

        public async Task<int> GetCurrentStreakAsync()
        {
            var entries = await _context.JournalEntries
                .OrderByDescending(e => e.CreatedDate)
                .Select(e => e.CreatedDate.Date)
                .Distinct()
                .ToListAsync();

            if (entries.Count == 0)
                return 0;

            int streak = 0;
            var currentDate = DateTime.Now.Date;

            // Check if there's an entry today or yesterday
            if (entries[0] != currentDate && entries[0] != currentDate.AddDays(-1))
                return 0;

            foreach (var date in entries)
            {
                if (date == currentDate.AddDays(-streak) || date == currentDate.AddDays(-streak - 1))
                {
                    streak++;
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        public async Task<int> GetLongestStreakAsync()
        {
            var entries = await _context.JournalEntries
                .OrderBy(e => e.CreatedDate)
                .Select(e => e.CreatedDate.Date)
                .Distinct()
                .ToListAsync();

            if (entries.Count == 0)
                return 0;

            int longestStreak = 1;
            int currentStreak = 1;

            for (int i = 1; i < entries.Count; i++)
            {
                if ((entries[i] - entries[i - 1]).Days == 1)
                {
                    currentStreak++;
                    longestStreak = Math.Max(longestStreak, currentStreak);
                }
                else
                {
                    currentStreak = 1;
                }
            }

            return longestStreak;
        }

        public async Task<double> GetAverageWordsPerEntryAsync()
        {
            var entries = await _context.JournalEntries.ToListAsync();
            if (entries.Count == 0)
                return 0;

            var totalWords = entries.Sum(e => e.Content.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length);
            return Math.Round((double)totalWords / entries.Count);
        }

        public async Task DeleteAllDataAsync()
        {
            _context.JournalEntries.RemoveRange(_context.JournalEntries);
            _context.Tags.RemoveRange(_context.Tags);
            await _context.SaveChangesAsync();
        }
    }
}
