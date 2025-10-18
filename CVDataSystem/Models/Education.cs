using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Swashbuckle.AspNetCore.Annotations;

namespace CVDataSystem.Models;

[SwaggerSchema(Description = "Represents an education entry in a person's CV")]
public class Education
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [SwaggerSchema(Description = "Unique identifier for the education entry (auto-generated)", ReadOnly = true)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    [SwaggerSchema(Description = "Name of the school or institution")]
    public string School { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    [SwaggerSchema(Description = "Degree or certification obtained")]
    public string Degree { get; set; } = string.Empty;
    
    [Required]
    [SwaggerSchema(Description = "Date when education started")]
    public DateTime StartDate { get; set; }
    
    [SwaggerSchema(Description = "Date when education ended (null if ongoing)")]
    public DateTime? EndDate { get; set; }
    
    // Foreign key
    [SwaggerSchema(Description = "ID of the person this education belongs to (optional when creating through a person)", ReadOnly = false)]
    public int PersonId { get; set; }
    
    // Navigation property
    [JsonIgnore]
    [SwaggerSchema(Description = "Reference to the person", Nullable = true)]
    public Person? Person { get; set; }
} 