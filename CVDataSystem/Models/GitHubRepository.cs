using Swashbuckle.AspNetCore.Annotations;

namespace CVDataSystem.Models;

[SwaggerSchema(Description = "Represents a GitHub repository retrieved from the GitHub API")]
public class GitHubRepository
{
    [SwaggerSchema(Description = "Name of the repository")]
    public string Name { get; set; } = string.Empty;
    
    [SwaggerSchema(Description = "Primary programming language used in the repository (unknown if not specified)")]
    public string Language { get; set; } = "unknown";
    
    [SwaggerSchema(Description = "Repository description (missing if not provided)")]
    public string Description { get; set; } = "missing";
    
    [SwaggerSchema(Description = "URL to view the repository in a web browser")]
    public string HtmlUrl { get; set; } = string.Empty;
} 