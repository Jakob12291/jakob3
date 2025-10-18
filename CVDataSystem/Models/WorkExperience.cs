using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Swashbuckle.AspNetCore.Annotations;

namespace CVDataSystem.Models;

[SwaggerSchema(Description = "Represents a work experience entry in a person's CV")]
public class WorkExperience
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [SwaggerSchema(Description = "Unique identifier for the work experience entry (auto-generated)", ReadOnly = true)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    [SwaggerSchema(Description = "Job title or position")]
    public string JobTitle { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    [SwaggerSchema(Description = "Company or organization name")]
    public string Company { get; set; } = string.Empty;
    
    [StringLength(1000)]
    [SwaggerSchema(Description = "Description of responsibilities and achievements")]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [SwaggerSchema(Description = "Date when employment started")]
    public DateTime StartDate { get; set; }
    
    [SwaggerSchema(Description = "Date when employment ended (null if current job)")]
    public DateTime? EndDate { get; set; }
    
    // Foreign key
    [SwaggerSchema(Description = "ID of the person this work experience belongs to (optional when creating through a person)", ReadOnly = false)]
    public int PersonId { get; set; }
    
    // Navigation property
    [JsonIgnore]
    [SwaggerSchema(Description = "Reference to the person", Nullable = true)]
    public Person? Person { get; set; }
} 