using System.ComponentModel.DataAnnotations;
namespace WeChooz.TechAssessment.Domain.Entities;
public class Course
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;
    [Required]
    public string LongDescriptionMarkdown { get; set; } = string.Empty;
    [Required]
    public int DurationDays { get; set; }
    [Required]
    [MaxLength(200)]
    public string TargetAudience { get; set; } = string.Empty;
    [Required]
    public int MaxCapacity { get; set; }
    [Required]
    [MaxLength(100)]
    public string TrainerFirstName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string TrainerLastName { get; set; } = string.Empty;
    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
