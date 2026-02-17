namespace kpss_backend.Models;

public class Topic
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    // Navigation Properties
    public ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
