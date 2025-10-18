using CVDataSystem.Data;
using CVDataSystem.Endpoints;
using CVDataSystem.Models;
using CVDataSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Any;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

builder.Services.AddDbContext<CVDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<PersonService>();
builder.Services.AddScoped<EducationService>();
builder.Services.AddScoped<WorkExperienceService>();
builder.Services.AddScoped<GitHubService>();

builder.Services.AddHttpClient();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CV Data System API",
        Version = "v1"
    });
    
    c.CustomSchemaIds(type => type.Name);
    
    c.EnableAnnotations();
    
    c.TagActionsBy(api => {
        if (api.RelativePath != null && api.RelativePath.Contains("/people"))
            return new[] { "People" };
        else if (api.RelativePath != null && api.RelativePath.Contains("/educations")) 
            return new[] { "Educations" };
        else if (api.RelativePath != null && api.RelativePath.Contains("/work-experiences"))
            return new[] { "Work Experiences" };
        else if (api.RelativePath != null && api.RelativePath.Contains("/github"))
            return new[] { "GitHub" };
        else
            return new[] { "Default" };
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CV Data System API v1");
        c.RoutePrefix = string.Empty; 
        c.DefaultModelsExpandDepth(-1); 
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
        c.EnableTryItOutByDefault();
        c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Example);
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
    });
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<CVDbContext>();
        dbContext.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// Register all endpoints
app.RegisterEndpoints();

app.Run();
