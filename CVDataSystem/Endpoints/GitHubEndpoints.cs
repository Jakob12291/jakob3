using CVDataSystem.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace CVDataSystem.Endpoints;

public static class GitHubEndpoints
{
    public static void RegisterEndpoints(WebApplication app)
    {
        app.MapGet("/api/github/{username}", GetGitHubRepositories)
            .WithName("GetGitHubRepositories")
            .WithOpenApi(GetGitHubRepositoriesOpenApiOperation);
    }

    private static async Task<IResult> GetGitHubRepositories(string username, GitHubService gitHubService)
    {
        var result = await gitHubService.GetUserRepositoriesAsync(username);
        
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage?.Contains("404") == true || result.ErrorMessage == "No repositories found")
            {
                return Results.NotFound(new { message = $"GitHub user '{username}' not found or has no public repositories" });
            }
            
            return Results.Problem(new ProblemDetails { 
                Title = "GitHub API Error",
                Detail = result.ErrorMessage,
                Status = StatusCodes.Status500InternalServerError
            });
        }
        
        return Results.Ok(new { 
            message = $"Successfully retrieved {result.Repositories!.Count} repositories for GitHub user '{username}'", 
            data = result.Repositories 
        });
    }

    private static OpenApiOperation GetGitHubRepositoriesOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get GitHub repositories";
        operation.Description = "Retrieves public repositories for a GitHub user";
        operation.Parameters[0].Description = "GitHub username";
        return operation;
    }
} 