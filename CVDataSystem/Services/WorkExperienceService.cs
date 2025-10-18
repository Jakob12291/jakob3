using CVDataSystem.Data;
using CVDataSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CVDataSystem.Services;

public class WorkExperienceService
{
    private readonly CVDbContext _context;

    public WorkExperienceService(CVDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkExperience>> GetAllAsync()
    {
        return await _context.WorkExperiences.ToListAsync();
    }

    public async Task<WorkExperience?> GetByIdAsync(int id)
    {
        return await _context.WorkExperiences.FindAsync(id);
    }

    public async Task<(bool IsSuccess, WorkExperience? WorkExperience, string? ErrorMessage)> CreateAsync(WorkExperience workExperience)
    {
        if (await _context.People.FindAsync(workExperience.PersonId) == null)
        {
            return (false, null, "Invalid PersonId");
        }

        _context.WorkExperiences.Add(workExperience);
        await _context.SaveChangesAsync();
        return (true, workExperience, null);
    }

    public async Task<(bool IsSuccess, string? ErrorMessage)> UpdateAsync(int id, WorkExperience workExperience)
    {
        var existingWorkExperience = await _context.WorkExperiences.FindAsync(id);
        if (existingWorkExperience == null)
        {
            return (false, "Work experience not found");
        }

        if (workExperience.PersonId != 0 && await _context.People.FindAsync(workExperience.PersonId) == null)
        {
            return (false, "Invalid PersonId");
        }

        if (!string.IsNullOrEmpty(workExperience.JobTitle))
            existingWorkExperience.JobTitle = workExperience.JobTitle;
            
        if (!string.IsNullOrEmpty(workExperience.Company))
            existingWorkExperience.Company = workExperience.Company;
            
        if (!string.IsNullOrEmpty(workExperience.Description))
            existingWorkExperience.Description = workExperience.Description;
            
        if (workExperience.StartDate != default)
            existingWorkExperience.StartDate = workExperience.StartDate;
            
        if (workExperience.EndDate.HasValue)
            existingWorkExperience.EndDate = workExperience.EndDate;
            
        if (workExperience.PersonId != 0)
            existingWorkExperience.PersonId = workExperience.PersonId;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var workExperience = await _context.WorkExperiences.FindAsync(id);
        if (workExperience == null)
        {
            return false;
        }

        _context.WorkExperiences.Remove(workExperience);
        await _context.SaveChangesAsync();
        return true;
    }
} 