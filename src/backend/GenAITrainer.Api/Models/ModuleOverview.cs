namespace GenAITrainer.Api.Models;

public sealed class ModuleOverview
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public string[] Objectives { get; set; } = Array.Empty<string>();
    public string[] CoreTopics { get; set; } = Array.Empty<string>();
}
