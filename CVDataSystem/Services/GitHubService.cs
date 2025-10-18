using CVDataSystem.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CVDataSystem.Services;

public class GitHubService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public GitHubService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<(bool IsSuccess, List<GitHubRepository>? Repositories, string? ErrorMessage)> GetUserRepositoriesAsync(string username)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("User-Agent", "CV-Data-System");
            
            var response = await client.GetAsync($"https://api.github.com/users/{username}/repos");
            
            if (!response.IsSuccessStatusCode)
            {
                return (false, null, $"GitHub API returned {response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var repositories = JsonSerializer.Deserialize<List<GitHubRepositoryResponse>>(content, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (repositories == null || !repositories.Any())
            {
                return (false, null, "No repositories found");
            }

            var result = repositories.Select(repo => new GitHubRepository
            {
                Name = repo.Name ?? string.Empty,
                Language = repo.Language ?? "unknown",
                Description = repo.Description ?? "missing",
                HtmlUrl = repo.HtmlUrl ?? string.Empty
            }).ToList();

            return (true, result, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error accessing GitHub API: {ex.Message}");
        }
    }
}

public class GitHubRepositoryResponse
{
    public string? Name { get; set; }
    public string? Language { get; set; }
    public string? Description { get; set; }
    
    [JsonPropertyName("html_url")]
    public string? HtmlUrl { get; set; }
} 