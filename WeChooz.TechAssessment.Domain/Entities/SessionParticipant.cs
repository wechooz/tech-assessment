using System.ComponentModel.DataAnnotations;
namespace WeChooz.TechAssessment.Domain.Entities;
public class SessionParticipant
{
    public Guid Id { get; set; }
    [Required]
    public Guid SessionId { get; set; }
    [Required]
    public Guid ParticipantId { get; set; }
    [MaxLength(50)]
    public string Status { get; set; }

    public virtual Session Session { get; set; } = null!;
    public virtual Participant Participant { get; set; } = null!;
}