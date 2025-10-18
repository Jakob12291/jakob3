using Microsoft.AspNetCore.Builder;

namespace CVDataSystem.Endpoints;

public static class EndpointExtensions
{
    public static WebApplication RegisterEndpoints(this WebApplication app)
    {
        PersonEndpoints.RegisterEndpoints(app);
        EducationEndpoints.RegisterEndpoints(app);
        WorkExperienceEndpoints.RegisterEndpoints(app);
        GitHubEndpoints.RegisterEndpoints(app);
        
        return app;
    }
} 