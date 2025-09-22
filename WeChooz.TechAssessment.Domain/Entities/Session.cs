using System.ComponentModel.DataAnnotations;
namespace WeChooz.TechAssessment.Domain.Entities;
public class Session
{
    public Guid Id { get; set; }
    [Required]
    public Guid CourseId { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    [MaxLength(50)]
    public string DeliveryMode { get; set; } = string.Empty;
    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<SessionParticipant> SessionParticipants { get; set; } = new List<SessionParticipant>();

    public virtual ICollection<Participant> Participants { get; set; } = new List<Participant>();
}