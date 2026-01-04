using Microsoft.EntityFrameworkCore;
using Dailyupdate.Models;

namespace Dailyupdate.Data
{
    public class JournalContext : DbContext
    {
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Tag> Tags { get; set; }

        public JournalContext(DbContextOptions<JournalContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure many-to-many relationship between JournalEntry and Tag
            modelBuilder.Entity<JournalEntry>()
                .HasMany(e => e.Tags)
                .WithMany(t => t.JournalEntries)
                .UsingEntity(j => j.ToTable("JournalEntryTags"));

            // Configure indexes for better query performance
            modelBuilder.Entity<JournalEntry>()
                .HasIndex(e => e.CreatedDate);

            modelBuilder.Entity<Tag>()
                .HasIndex(t => t.Name)
                .IsUnique();
        }
    }
}
