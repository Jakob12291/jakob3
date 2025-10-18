using CVDataSystem.Data;
using CVDataSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CVDataSystem.Services;

public class PersonService
{
    private readonly CVDbContext _context;

    public PersonService(CVDbContext context)
    {
        _context = context;
    }

    public async Task<List<Person>> GetAllAsync()
    {
        return await _context.People
            .Include(p => p.Educations)
            .Include(p => p.WorkExperiences)
            .ToListAsync();
    }

    public async Task<Person?> GetByIdAsync(int id)
    {
        return await _context.People
            .Include(p => p.Educations)
            .Include(p => p.WorkExperiences)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Person> CreateAsync(Person person)
    {
        if (person.Educations != null)
        {
            foreach (var education in person.Educations)
            {
                education.Person = null;
                education.PersonId = 0; 
            }
        }
        
        if (person.WorkExperiences != null)
        {
            foreach (var workExperience in person.WorkExperiences)
            {
                workExperience.Person = null;
                workExperience.PersonId = 0; 
            }
        }
        
        _context.People.Add(person);
        await _context.SaveChangesAsync();
        
        if (person.Educations != null && person.Educations.Any())
        {
            foreach (var education in person.Educations)
            {
                if (education.PersonId == 0)
                {
                    education.PersonId = person.Id;
                }
            }
        }
        
        if (person.WorkExperiences != null && person.WorkExperiences.Any())
        {
            foreach (var workExperience in person.WorkExperiences)
            {
                if (workExperience.PersonId == 0)
                {
                    workExperience.PersonId = person.Id;
                }
            }
        }
        
        if ((person.Educations != null && person.Educations.Any()) || 
            (person.WorkExperiences != null && person.WorkExperiences.Any()))
        {
            await _context.SaveChangesAsync();
        }
        
        return person;
    }

    public async Task<bool> UpdateAsync(int id, Person person)
    {
        var existingPerson = await _context.People
            .Include(p => p.Educations)
            .Include(p => p.WorkExperiences)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (existingPerson == null)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(person.Name))
            existingPerson.Name = person.Name;
            
        if (!string.IsNullOrEmpty(person.Description))
            existingPerson.Description = person.Description;
            
        if (!string.IsNullOrEmpty(person.Email))
            existingPerson.Email = person.Email;
            
        if (!string.IsNullOrEmpty(person.Phone))
            existingPerson.Phone = person.Phone;

        if (person.Educations != null && person.Educations.Any())
        {
            _context.Educations.RemoveRange(existingPerson.Educations);
            
            foreach (var education in person.Educations)
            {
                education.PersonId = id;
                education.Person = null; 
                _context.Educations.Add(education);
            }
        }
        
        if (person.WorkExperiences != null && person.WorkExperiences.Any())
        {
            _context.WorkExperiences.RemoveRange(existingPerson.WorkExperiences);
            
            foreach (var workExperience in person.WorkExperiences)
            {
                workExperience.PersonId = id;
                workExperience.Person = null; 
                _context.WorkExperiences.Add(workExperience);
            }
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var person = await _context.People.FindAsync(id);
        if (person == null)
        {
            return false;
        }

        _context.People.Remove(person);
        await _context.SaveChangesAsync();
        return true;
    }
} 