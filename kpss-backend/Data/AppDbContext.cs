using Microsoft.EntityFrameworkCore;
using kpss_backend.Models;

namespace kpss_backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Flashcard> Flashcards { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Option> Options { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Optional: Ensure relationships are configured properly if conventions are not enough
        // Lesson -> Topics
        modelBuilder.Entity<Lesson>()
            .HasMany(l => l.Topics)
            .WithOne(t => t.Lesson)
            .HasForeignKey(t => t.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        // Topic -> Flashcards
        modelBuilder.Entity<Topic>()
            .HasMany(t => t.Flashcards)
            .WithOne(f => f.Topic)
            .HasForeignKey(f => f.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        // Topic -> Questions
        modelBuilder.Entity<Topic>()
            .HasMany(t => t.Questions)
            .WithOne(q => q.Topic)
            .HasForeignKey(q => q.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        // Question -> Options
        modelBuilder.Entity<Question>()
            .HasMany(q => q.Options)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
