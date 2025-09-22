using System.ComponentModel.DataAnnotations;
namespace WeChooz.TechAssessment.Domain.Entities;
public class Participant
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MaxLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    public virtual ICollection<SessionParticipant> SessionParticipants { get; set; } = new List<SessionParticipant>();

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}