using GenAITrainer.Api.Data;
using GenAITrainer.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITrainingRepository, InMemoryTrainingRepository>();

var app = builder.Build();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }));

app.MapGet("/api/modules", (ITrainingRepository repo) => Results.Ok(repo.GetModules()));
app.MapGet("/api/modules/{id}", (string id, ITrainingRepository repo) =>
{
    var module = repo.GetModuleById(id);
    return module is not null ? Results.Ok(module) : Results.NotFound();
});

app.MapGet("/api/prompts", (ITrainingRepository repo) => Results.Ok(repo.GetPromptTemplates()));

app.MapGet("/api/dashboard", (ITrainingRepository repo) => Results.Ok(repo.GetDashboard()));

app.MapPost("/api/progress", (ProgressRecord progress, ITrainingRepository repo) =>
{
    repo.UpdateProgress(progress);
    return Results.Ok(new { message = "progress recorded" });
});

app.MapGet("/api/capstone", (ITrainingRepository repo) => Results.Ok(repo.GetCapstoneProjects()));

app.MapPost("/api/auth/login", (LoginRequest request) =>
{
    if (request.Email?.EndsWith("@example.com") == true)
    {
        return Results.Ok(new { token = "demo-token", user = new { id = "user-01", name = "Demo Learner", role = "learner" } });
    }

    return Results.Unauthorized();
});

app.Run();

public record ProgressUpdate(string UserId, string ModuleId, string LessonId, string Status, int Score);
public record LoginRequest(string Email, string Password);
