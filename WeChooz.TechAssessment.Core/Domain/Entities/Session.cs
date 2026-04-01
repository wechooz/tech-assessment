using WeChooz.TechAssessment.Core.Domain.Enums;

namespace WeChooz.TechAssessment.Core.Domain.Entities;

public class Session
{
    public Guid Id { get; set; }
    public Guid CoursId { get; set; }
    public Cours Cours { get; set; } = null!;
    public DateTime DateDebut { get; set; }
    public ModeDelivrance ModeDelivrance { get; set; }

    public ICollection<Participant> Participants { get; set; } = new List<Participant>();
}
