namespace kpss_backend.Models;

public class Question
{
    public int Id { get; set; }
    public required string Text { get; set; }
    public string? ImageUrl { get; set; }
    public string? Explanation { get; set; }

    public int TopicId { get; set; }
    public Topic? Topic { get; set; }

    // A question has multiple options
    public ICollection<Option> Options { get; set; } = new List<Option>();
}
