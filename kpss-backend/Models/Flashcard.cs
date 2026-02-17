namespace kpss_backend.Models;

public class Flashcard
{
    public int Id { get; set; }
    public required string FrontText { get; set; }
    public required string BackText { get; set; }

    public int TopicId { get; set; }
    public Topic? Topic { get; set; }
}
