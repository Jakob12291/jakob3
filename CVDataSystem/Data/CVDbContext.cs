using CVDataSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CVDataSystem.Data;

public class CVDbContext : DbContext
{
    public CVDbContext(DbContextOptions<CVDbContext> options) 
        : base(options)
    {
    }
    
    public DbSet<Person> People { get; set; } = null!;
    public DbSet<Education> Educations { get; set; } = null!;
    public DbSet<WorkExperience> WorkExperiences { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>()
            .HasMany(p => p.Educations)
            .WithOne(e => e.Person)
            .HasForeignKey(e => e.PersonId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<Person>()
            .HasMany(p => p.WorkExperiences)
            .WithOne(e => e.Person)
            .HasForeignKey(e => e.PersonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
} 