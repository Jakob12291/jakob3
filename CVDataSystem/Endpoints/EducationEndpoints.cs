using CVDataSystem.Models;
using CVDataSystem.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

namespace CVDataSystem.Endpoints;

public static class EducationEndpoints
{
    public static void RegisterEndpoints(WebApplication app)
    {
        app.MapGet("/api/educations", GetAllEducations)
            .WithName("GetAllEducations")
            .WithOpenApi(GetAllEducationsOpenApiOperation);

        app.MapGet("/api/educations/{id}", GetEducationById)
            .WithName("GetEducationById")
            .WithOpenApi(GetEducationByIdOpenApiOperation);

        app.MapPost("/api/educations", CreateEducation)
            .WithName("CreateEducation")
            .WithOpenApi(CreateEducationOpenApiOperation);

        app.MapPut("/api/educations/{id}", UpdateEducation)
            .WithName("UpdateEducation")
            .WithOpenApi(UpdateEducationOpenApiOperation);

        app.MapDelete("/api/educations/{id}", DeleteEducation)
            .WithName("DeleteEducation")
            .WithOpenApi(DeleteEducationOpenApiOperation);
    }

    private static async Task<IResult> GetAllEducations(EducationService educationService)
    {
        var educations = await educationService.GetAllAsync();
        return Results.Ok(new { message = "Education records retrieved successfully", data = educations });
    }

    private static async Task<IResult> GetEducationById(int id, EducationService educationService)
    {
        var education = await educationService.GetByIdAsync(id);
        return education != null 
            ? Results.Ok(new { message = "Education record retrieved successfully", data = education }) 
            : Results.NotFound(new { message = $"Education record with ID {id} not found" });
    }

    private static async Task<IResult> CreateEducation(Education education, EducationService educationService)
    {
        var result = await educationService.CreateAsync(education);
        
        if (!result.IsSuccess)
        {
            return Results.BadRequest(new { message = result.ErrorMessage });
        }
        
        return Results.Created($"/api/educations/{result.Education!.Id}", 
            new { message = "Education record created successfully", data = result.Education });
    }

    private static async Task<IResult> UpdateEducation(int id, Education education, EducationService educationService)
    {
        var result = await educationService.UpdateAsync(id, education);
        
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "Education not found")
            {
                return Results.NotFound(new { message = $"Education record with ID {id} not found" });
            }
            
            return Results.BadRequest(new { message = result.ErrorMessage });
        }
        
        return Results.Ok(new { message = $"Education record with ID {id} updated successfully" });
    }

    private static async Task<IResult> DeleteEducation(int id, EducationService educationService)
    {
        var result = await educationService.DeleteAsync(id);
        return result 
            ? Results.Ok(new { message = $"Education record with ID {id} deleted successfully" }) 
            : Results.NotFound(new { message = $"Education record with ID {id} not found" });
    }

    private static OpenApiOperation GetAllEducationsOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get all educations";
        operation.Description = "Retrieves a list of all education records";
        return operation;
    }

    private static OpenApiOperation GetEducationByIdOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get education by ID";
        operation.Description = "Retrieves a specific education record by its ID";
        operation.Parameters[0].Description = "The ID of the education record to retrieve";
        return operation;
    }

    private static OpenApiOperation CreateEducationOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Create a new education record";
        operation.Description = "Creates a new education record with the provided information";
        operation.RequestBody.Description = "Education information to create. You don't need to include ID.";
        return operation;
    }

    private static OpenApiOperation UpdateEducationOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Update an education record";
        operation.Description = "Updates an existing education record with the provided information. Supports partial updates - only fields you include will be updated.";
        operation.Parameters[0].Description = "The ID of the education record to update";
        operation.RequestBody.Description = "Updated education information. You only need to include the fields you want to update - omitted fields will remain unchanged.";
        
        if (operation.RequestBody.Content.TryGetValue("application/json", out var content))
        {
            content.Example = new OpenApiObject
            {
                ["school"] = new OpenApiString("Updated School Name"),
                ["degree"] = new OpenApiString("Updated Degree")
            };
        }
        
        return operation;
    }

    private static OpenApiOperation DeleteEducationOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Delete an education record";
        operation.Description = "Deletes an education record with the specified ID";
        operation.Parameters[0].Description = "The ID of the education record to delete";
        return operation;
    }
} 