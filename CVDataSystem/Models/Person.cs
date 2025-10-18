using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Swashbuckle.AspNetCore.Annotations;

namespace CVDataSystem.Models;

[SwaggerSchema(Description = "Represents a person's personal information")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [SwaggerSchema(Description = "Unique identifier for the person (auto-generated)", ReadOnly = true)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    [SwaggerSchema(Description = "Person's full name")]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    [SwaggerSchema(Description = "Brief description or bio")]
    public string Description { get; set; } = string.Empty;
    
    [StringLength(100)]
    [EmailAddress]
    [SwaggerSchema(Description = "Email address")]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(20)]
    [Phone]
    [SwaggerSchema(Description = "Phone number")]
    public string Phone { get; set; } = string.Empty;
    
    // Navigation properties
    [SwaggerSchema(Description = "List of education entries for this person")]
    public List<Education> Educations { get; set; } = new();
    
    [SwaggerSchema(Description = "List of work experience entries for this person")]
    public List<WorkExperience> WorkExperiences { get; set; } = new();
} 