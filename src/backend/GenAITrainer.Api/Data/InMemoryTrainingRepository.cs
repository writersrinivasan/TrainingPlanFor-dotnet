using GenAITrainer.Api.Models;

namespace GenAITrainer.Api.Data;

public sealed class InMemoryTrainingRepository : ITrainingRepository
{
    private readonly IList<ModuleOverview> _modules;
    private readonly IList<PromptTemplate> _prompts;
    private readonly IList<CapstoneProject> _capstones;
    private readonly List<ProgressRecord> _progress = new();

    public InMemoryTrainingRepository()
    {
        _modules = CreateModules();
        _prompts = CreatePromptTemplates();
        _capstones = CreateCapstoneProjects();
    }

    public IEnumerable<ModuleOverview> GetModules() => _modules;

    public ModuleOverview? GetModuleById(string id) => _modules.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<PromptTemplate> GetPromptTemplates() => _prompts;

    public DashboardSummary GetDashboard()
    {
        var completed = _progress.Where(p => p.Status.Equals("completed", StringComparison.OrdinalIgnoreCase)).Select(p => p.ModuleId).Distinct().Count();
        return new DashboardSummary
        {
            TotalModules = _modules.Count,
            CompletedModules = completed,
            ActiveUsers = 124,
            AvailablePromptTemplates = _prompts.Count,
            ModuleProgress = _modules.Select(m => new ModuleProgress
            {
                ModuleId = m.Id,
                Title = m.Title,
                CompletedLessons = _progress.Count(p => p.ModuleId == m.Id && p.Status.Equals("completed", StringComparison.OrdinalIgnoreCase)),
                TotalLessons = 4
            }).ToArray()
        };
    }

    public void UpdateProgress(ProgressRecord progress)
    {
        var existing = _progress.FirstOrDefault(p => p.UserId == progress.UserId && p.ModuleId == progress.ModuleId && p.LessonId == progress.LessonId);
        if (existing is not null)
        {
            existing.Status = progress.Status;
            existing.Score = progress.Score;
            existing.UpdatedAt = DateTime.UtcNow;
            return;
        }

        progress.UpdatedAt = DateTime.UtcNow;
        _progress.Add(progress);
    }

    public IEnumerable<CapstoneProject> GetCapstoneProjects() => _capstones;

    private static IList<ModuleOverview> CreateModules()
    {
        return new List<ModuleOverview>
        {
            new ModuleOverview { Id = "module-01", Title = "GenAI Foundations for .NET", Summary = "Understand GenAI fundamentals, enterprise use cases, and how .NET teams adopt AI.", Duration = "2 hours", Sequence = 1,
                Objectives = new[] { "Define GenAI concepts", "Compare AI models", "Explain risk and governance" },
                CoreTopics = new[] { "LLMs", "Embeddings", "Copilot basics" } },
            new ModuleOverview { Id = "module-02", Title = "Enterprise AI Architecture for .NET", Summary = "Learn architecture patterns that embed AI safely into .NET solutions.", Duration = "2 hours", Sequence = 2,
                Objectives = new[] { "Design secure AI architecture", "Map service boundaries", "Choose deployment patterns" },
                CoreTopics = new[] { "Backend AI proxy", "Microservices", "Policy enforcement" } },
            new ModuleOverview { Id = "module-03", Title = "Prompt Engineering & Enterprise Prompt Lab", Summary = "Build reusable prompt templates and manage prompt quality in enterprise workflows.", Duration = "2 hours", Sequence = 3,
                Objectives = new[] { "Create reusable prompts", "Implement prompt patterns", "Measure prompt fitness" },
                CoreTopics = new[] { "Few-shot prompts", "Prompt versioning", "Evaluation metrics" } },
            new ModuleOverview { Id = "module-04", Title = "Copilot & Codex Integration", Summary = "Use AI-assisted coding tools in .NET IDE workflows with enterprise guardrails.", Duration = "2 hours", Sequence = 4,
                Objectives = new[] { "Integrate Copilot", "Review generated code", "Manage tooling risk" },
                CoreTopics = new[] { "IDE augmentation", "Code review", "Policy checks" } },
            new ModuleOverview { Id = "module-05", Title = "Data, Retrieval, and Memory", Summary = "Design retrieval-augmented GenAI systems and secure enterprise memory stores.", Duration = "2 hours", Sequence = 5,
                Objectives = new[] { "Implement RAG", "Manage embeddings", "Protect retrieval data" },
                CoreTopics = new[] { "Vector search", "Knowledge graphs", "Session memory" } },
            new ModuleOverview { Id = "module-06", Title = "Enterprise Workflow & Governance", Summary = "Build governance workflows, audit controls, and approval processes for AI projects.", Duration = "2 hours", Sequence = 6,
                Objectives = new[] { "Define AI policy", "Create governance workflows", "Audit prompt usage" },
                CoreTopics = new[] { "Compliance", "Approval workflows", "Audit trails" } },
            new ModuleOverview { Id = "module-07", Title = "Data Privacy and Security", Summary = "Secure prompt data, manage secrets, and enforce privacy in GenAI systems.", Duration = "2 hours", Sequence = 7,
                Objectives = new[] { "Classify data", "Sanitize prompts", "Protect keys" },
                CoreTopics = new[] { "Encryption", "DLP", "Key vaults" } },
            new ModuleOverview { Id = "module-08", Title = "Testing & QA for GenAI-enabled .NET Systems", Summary = "Verify AI-generated behavior with regression suites, QA checks, and human review.", Duration = "2 hours", Sequence = 8,
                Objectives = new[] { "Automate prompt tests", "Validate outputs", "Build regression coverage" },
                CoreTopics = new[] { "Test oracles", "Prompt drift", "Quality metrics" } },
            new ModuleOverview { Id = "module-09", Title = "Refactoring, Maintainability, and Developer Productivity", Summary = "Use AI for sustainable refactor, code quality, and developer productivity improvements.", Duration = "2 hours", Sequence = 9,
                Objectives = new[] { "Refactor with AI", "Preserve maintainability", "Measure productivity" },
                CoreTopics = new[] { "Code smells", "Technical debt", "Documentation" } },
            new ModuleOverview { Id = "module-10", Title = "Team Analytics and Adoption", Summary = "Measure adoption, performance, and ROI for enterprise GenAI training programs.", Duration = "2 hours", Sequence = 10,
                Objectives = new[] { "Track adoption", "Analyze cohorts", "Report ROI" },
                CoreTopics = new[] { "Engagement metrics", "Cohort analysis", "Certifications" } },
            new ModuleOverview { Id = "module-11", Title = "Enterprise Product Development Lifecycle Simulation", Summary = "Simulate the full product lifecycle from requirements to deployment with multi-agent workflows.", Duration = "4 hours", Sequence = 11,
                Objectives = new[] { "Run SDLC simulation", "Orchestrate agents", "Deploy a capstone feature" },
                CoreTopics = new[] { "Prompt chaining", "skills.md", "CI/CD" } }
        };
    }

    private static IList<PromptTemplate> CreatePromptTemplates()
    {
        return new List<PromptTemplate>
        {
            new PromptTemplate { Id = "prompt-01", Title = ".NET Requirement to User Story", Category = "Requirements", Template = "Convert this requirement into user stories with acceptance criteria.", Example = "Build a progress dashboard for learners." },
            new PromptTemplate { Id = "prompt-02", Title = "Copilot Code Review", Category = "Code", Template = "Review the following C# code and suggest improvements for security and maintainability.", Example = "public class ..." },
            new PromptTemplate { Id = "prompt-03", Title = "Prompt Template Builder", Category = "Prompt Engineering", Template = "Create a reusable prompt template for generating API contracts in .NET.", Example = "Generate a minimal API controller from this model." }
        };
    }

    private static IList<CapstoneProject> CreateCapstoneProjects()
    {
        return new List<CapstoneProject>
        {
            new CapstoneProject { Id = "capstone-01", Title = "GenAI Training Platform MVP", Description = "Build an interactive learning dashboard, prompt lab, assessment engine, and governance summary panel.", Status = "not-started", Deliverables = new[] { "Dashboard", "Module library", "Prompt lab", "Admin analytics" } }
        };
    }
}
