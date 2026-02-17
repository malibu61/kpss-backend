namespace kpss_backend.Models;

public class Option
{
    public int Id { get; set; }
    public required string Text { get; set; }
    public bool IsCorrect { get; set; }

    public int QuestionId { get; set; }
    // JsonIgnore to avoid cycle when serializing parent Question with included Options if simple serialization is used,
    // but .NET 8/9 usually handles it well with configuration. However, simpler is better.
    // The user didn't ask for DTOs, so we expose entities directly. 
    // Usually looping happens with Options -> Question -> Options.
    // I can leave it for now or add [JsonIgnore] if needed.
    // I'll add `System.Text.Json.Serialization.JsonIgnore` just in case to be safe for direct API exposure.
    [System.Text.Json.Serialization.JsonIgnore] 
    public Question? Question { get; set; }
}
