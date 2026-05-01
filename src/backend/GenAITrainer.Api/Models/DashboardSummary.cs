namespace GenAITrainer.Api.Models;

public sealed class DashboardSummary
{
    public int TotalModules { get; set; }
    public int CompletedModules { get; set; }
    public int ActiveUsers { get; set; }
    public int AvailablePromptTemplates { get; set; }
    public IEnumerable<ModuleProgress> ModuleProgress { get; set; } = Array.Empty<ModuleProgress>();
}

public sealed class ModuleProgress
{
    public string ModuleId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int CompletedLessons { get; set; }
    public int TotalLessons { get; set; }
}
