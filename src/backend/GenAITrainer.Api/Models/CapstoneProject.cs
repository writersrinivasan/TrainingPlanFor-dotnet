namespace GenAITrainer.Api.Models;

public sealed class CapstoneProject
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "not-started";
    public string[] Deliverables { get; set; } = Array.Empty<string>();
}
