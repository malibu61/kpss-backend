namespace kpss_backend.Models;

public class Lesson
{
    public int Id { get; set; }
    public required string Name { get; set; }

    // Navigation Properties
    // A lesson has many topics
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
