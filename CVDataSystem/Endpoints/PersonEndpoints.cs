using CVDataSystem.Models;
using CVDataSystem.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

namespace CVDataSystem.Endpoints;

public static class PersonEndpoints
{
    public static void RegisterEndpoints(WebApplication app)
    {
        app.MapGet("/api/people", GetAllPeople)
            .WithName("GetAllPeople")
            .WithOpenApi(GetAllPeopleOpenApiOperation);

        app.MapGet("/api/people/{id}", GetPersonById)
            .WithName("GetPersonById")
            .WithOpenApi(GetPersonByIdOpenApiOperation);

        app.MapPost("/api/people", CreatePerson)
            .WithName("CreatePerson")
            .WithOpenApi(CreatePersonOpenApiOperation);

        app.MapPut("/api/people/{id}", UpdatePerson)
            .WithName("UpdatePerson")
            .WithOpenApi(UpdatePersonOpenApiOperation);

        app.MapDelete("/api/people/{id}", DeletePerson)
            .WithName("DeletePerson")
            .WithOpenApi(DeletePersonOpenApiOperation);
    }

    private static async Task<IResult> GetAllPeople(PersonService personService)
    {
        var people = await personService.GetAllAsync();
        return Results.Ok(new { message = "People retrieved successfully", data = people });
    }

    private static async Task<IResult> GetPersonById(int id, PersonService personService)
    {
        var person = await personService.GetByIdAsync(id);
        return person != null 
            ? Results.Ok(new { message = "Person retrieved successfully", data = person }) 
            : Results.NotFound(new { message = $"Person with ID {id} not found" });
    }

    private static async Task<IResult> CreatePerson(Person person, PersonService personService)
    {
        var createdPerson = await personService.CreateAsync(person);
        return Results.Created($"/api/people/{createdPerson.Id}", 
            new { message = "Person created successfully", data = createdPerson });
    }

    private static async Task<IResult> UpdatePerson(int id, Person person, PersonService personService)
    {
        var result = await personService.UpdateAsync(id, person);
        return result 
            ? Results.Ok(new { message = $"Person with ID {id} updated successfully" }) 
            : Results.NotFound(new { message = $"Person with ID {id} not found" });
    }

    private static async Task<IResult> DeletePerson(int id, PersonService personService)
    {
        var result = await personService.DeleteAsync(id);
        return result 
            ? Results.Ok(new { message = $"Person with ID {id} deleted successfully" }) 
            : Results.NotFound(new { message = $"Person with ID {id} not found" });
    }

    private static OpenApiOperation GetAllPeopleOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get all people";
        operation.Description = "Retrieves a list of all people in the system";
        return operation;
    }

    private static OpenApiOperation GetPersonByIdOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Get a person by ID";
        operation.Description = "Retrieves a specific person by their ID";
        operation.Parameters[0].Description = "The ID of the person to retrieve";
        return operation;
    }

    private static OpenApiOperation CreatePersonOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Create a new person";
        operation.Description = "Creates a new person with the provided information";
        operation.RequestBody.Description = "Person information to create. You don't need to include IDs or personId fields.";
        
        if (operation.RequestBody.Content.TryGetValue("application/json", out var content))
        {
            content.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("John Doe"),
                ["description"] = new OpenApiString("Software Developer"),
                ["email"] = new OpenApiString("john@example.com"),
                ["phone"] = new OpenApiString("123-456-7890"),
                ["educations"] = new OpenApiArray
                {
                    new OpenApiObject
                    {
                        ["school"] = new OpenApiString("University of Technology"),
                        ["degree"] = new OpenApiString("Computer Science"),
                        ["startDate"] = new OpenApiString("2018-09-01T00:00:00Z"),
                        ["endDate"] = new OpenApiString("2022-06-30T00:00:00Z")
                    }
                },
                ["workExperiences"] = new OpenApiArray
                {
                    new OpenApiObject
                    {
                        ["jobTitle"] = new OpenApiString("Software Developer"),
                        ["company"] = new OpenApiString("Tech Company"),
                        ["description"] = new OpenApiString("Developing web applications"),
                        ["startDate"] = new OpenApiString("2022-07-01T00:00:00Z"),
                        ["endDate"] = new OpenApiString(null)
                    }
                }
            };
        }
        
        return operation;
    }

    private static OpenApiOperation UpdatePersonOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Update a person";
        operation.Description = "Updates an existing person with the provided information. Supports partial updates - only fields you include will be updated.";
        operation.Parameters[0].Description = "The ID of the person to update";
        operation.RequestBody.Description = "Updated person information. You only need to include the fields you want to update - omitted fields will remain unchanged.";
        
        if (operation.RequestBody.Content.TryGetValue("application/json", out var content))
        {
            content.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("John Doe"),
                ["description"] = new OpenApiString("Senior Software Developer")
            };
        }
        
        return operation;
    }

    private static OpenApiOperation DeletePersonOpenApiOperation(OpenApiOperation operation)
    {
        operation.Summary = "Delete a person";
        operation.Description = "Deletes a person with the specified ID";
        operation.Parameters[0].Description = "The ID of the person to delete";
        return operation;
    }
} 