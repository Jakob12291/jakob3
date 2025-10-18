using CVDataSystem.Models;
using CVDataSystem.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

namespace CVDataSystem.Endpoints;

public static class WorkExperienceEndpoints
{
    public static void RegisterEndpoints(WebApplication app)
    {
        app.MapGet("/api/work-experiences", GetAllWorkExperiences)
            .WithName("GetAllWorkExperiences")
            .WithOpenApi(GetAllWorkExperiencesOpenApiOperation);

        app.MapGet("/api/work-experiences/{id}", GetWorkExperienceById)
            .WithName("GetWorkExperienceById")
            .WithOpenApi(GetWorkExperienceByIdOpenApiOperation);

        app.MapPost("/api/work-experiences", CreateWorkExperience)
            .WithName("CreateWorkExperience")
            .WithOpenApi(CreateWorkExperienceOpenApiOperation);

        app.MapPut("/api/work-experiences/{id}", UpdateWorkExperience)
            .WithName("UpdateWorkExperience")
            .WithOpenApi(UpdateWorkExperienceOpenApiOperation);

        app.MapDelete("/api/work-experiences/{id}", DeleteWorkExperience)
            .WithName("DeleteWorkExperience")
            .WithOpenApi(DeleteWorkExperienceOpenApiOperation);
    }

    private static async Task<IResult> GetAllWorkExperiences(WorkExperienceService workExperienceService)
    {
        var workExperiences = await workExperienceService.GetAllAsync();
        return Results.Ok(new { message = "Work experience records retrieved successfully", data = workExperiences });
    }

    private static async Task<IResult> GetWorkExperienceById(int id, WorkExperienceService workExperienceService)
    {
        var workExperience = await workExperienceService.GetByIdAsync(id);
        return workExperience != null 
            ? Results.Ok(new { message = "Work experience record retrieved successfully", data = workExperience }) 
            : Results.NotFound(new { message = $"Work experience record with ID {id} not found" });
    }

    private static async Task<IResult> CreateWorkExperience(WorkExperience workExperience, WorkExperienceService workExperienceService)
    {
        var result = await workExperienceService.CreateAsync(workExperience);
        
        if (!result.IsSuccess)
        {
            return Results.BadRequest(new { message = result.ErrorMessage });
        }
        
        return Results.Created($"/api/work-experiences/{result.WorkExperience!.Id}", 
            new { message = "Work experience record created successfully", data = result.WorkExperience });
    }

    private static async Task<IResult> UpdateWorkExperience(int id, WorkExperience workExperience, WorkExperienceService workExperienceService)
    {
        var result = await workExperienceService.UpdateAsync(id, workExperience);
        
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "Work experience not found")
            {
                return Results.NotFound(new { message = $"Work experience record with ID {id} not found" });
            }
            
            return Results.BadRequest(new { message = result.ErrorMessage });
        }
        
        return Results.Ok(new { message = $"Work experience record with ID {id} updated successfully" });
    }

    private static async Task<IResult> DeleteWorkExperience(int id, WorkExperienceService workExperienceService)
    {
        var result = await workExperienceService.DeleteAsync(id);
        return result 
            ? Results.Ok(new { message = $"Work experience record with ID {id} deleted successfully" }) 
            : Results.NotFound(new { message = $"Work experience record with ID {id} not found" });
    }

    private static OpenApiOperation GetAllWorkExperiencesOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get all work experiences";
        operation.Description = "Retrieves a list of all work experience records";
        return operation;
    }

    private static OpenApiOperation GetWorkExperienceByIdOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get work experience by ID";
        operation.Description = "Retrieves a specific work experience record by its ID";
        operation.Parameters[0].Description = "The ID of the work experience record to retrieve";
        return operation;
    }

    private static OpenApiOperation CreateWorkExperienceOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Create a new work experience record";
        operation.Description = "Creates a new work experience record with the provided information";
        operation.RequestBody.Description = "Work experience information to create. You don't need to include ID.";
        return operation;
    }

    private static OpenApiOperation UpdateWorkExperienceOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Update a work experience record";
        operation.Description = "Updates an existing work experience record with the provided information. Supports partial updates - only fields you include will be updated.";
        operation.Parameters[0].Description = "The ID of the work experience record to update";
        operation.RequestBody.Description = "Updated work experience information. You only need to include the fields you want to update - omitted fields will remain unchanged.";
        
        if (operation.RequestBody.Content.TryGetValue("application/json", out var content))
        {
            content.Example = new OpenApiObject
            {
                ["jobTitle"] = new OpenApiString("Updated Job Title"),
                ["company"] = new OpenApiString("Updated Company")
            };
        }
        
        return operation;
    }

    private static OpenApiOperation DeleteWorkExperienceOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Delete a work experience record";
        operation.Description = "Deletes a work experience record with the specified ID";
        operation.Parameters[0].Description = "The ID of the work experience record to delete";
        return operation;
    }
} 