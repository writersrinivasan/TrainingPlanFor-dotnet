namespace GenAITrainer.Api.Models;

public sealed class ProgressRecord
{
    public string UserId { get; set; } = string.Empty;
    public string ModuleId { get; set; } = string.Empty;
    public string LessonId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Score { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
