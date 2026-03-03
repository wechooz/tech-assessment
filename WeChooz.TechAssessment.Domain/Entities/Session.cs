using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Domain.Entities;

public class Session
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public DeliveryMode DeliveryMode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Course Course { get; set; } = null!;
    public ICollection<Participant> Participants { get; set; } = new List<Participant>();
}
