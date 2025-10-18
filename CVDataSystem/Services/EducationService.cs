using CVDataSystem.Data;
using CVDataSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CVDataSystem.Services;

public class EducationService
{
    private readonly CVDbContext _context;

    public EducationService(CVDbContext context)
    {
        _context = context;
    }

    public async Task<List<Education>> GetAllAsync()
    {
        return await _context.Educations.ToListAsync();
    }

    public async Task<Education?> GetByIdAsync(int id)
    {
        return await _context.Educations.FindAsync(id);
    }

    public async Task<(bool IsSuccess, Education? Education, string? ErrorMessage)> CreateAsync(Education education)
    {
        if (await _context.People.FindAsync(education.PersonId) == null)
        {
            return (false, null, "Invalid PersonId");
        }

        _context.Educations.Add(education);
        await _context.SaveChangesAsync();
        return (true, education, null);
    }

    public async Task<(bool IsSuccess, string? ErrorMessage)> UpdateAsync(int id, Education education)
    {
        var existingEducation = await _context.Educations.FindAsync(id);
        if (existingEducation == null)
        {
            return (false, "Education not found");
        }

        if (education.PersonId != 0 && await _context.People.FindAsync(education.PersonId) == null)
        {
            return (false, "Invalid PersonId");
        }

        if (!string.IsNullOrEmpty(education.School))
            existingEducation.School = education.School;
            
        if (!string.IsNullOrEmpty(education.Degree))
            existingEducation.Degree = education.Degree;
            
        if (education.StartDate != default)
            existingEducation.StartDate = education.StartDate;
            
        if (education.EndDate.HasValue)
            existingEducation.EndDate = education.EndDate;
            
        if (education.PersonId != 0)
            existingEducation.PersonId = education.PersonId;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var education = await _context.Educations.FindAsync(id);
        if (education == null)
        {
            return false;
        }

        _context.Educations.Remove(education);
        await _context.SaveChangesAsync();
        return true;
    }
} 