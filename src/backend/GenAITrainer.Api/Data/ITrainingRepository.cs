using GenAITrainer.Api.Models;

namespace GenAITrainer.Api.Data;

public interface ITrainingRepository
{
    IEnumerable<ModuleOverview> GetModules();
    ModuleOverview? GetModuleById(string id);
    IEnumerable<PromptTemplate> GetPromptTemplates();
    DashboardSummary GetDashboard();
    void UpdateProgress(ProgressRecord progress);
    IEnumerable<CapstoneProject> GetCapstoneProjects();
}
