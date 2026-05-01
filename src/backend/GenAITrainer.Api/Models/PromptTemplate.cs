namespace GenAITrainer.Api.Models;

public sealed class PromptTemplate
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Template { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
}
