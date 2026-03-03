namespace WeChooz.TechAssessment.Domain.Entities;

public class Participant
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Session Session { get; set; } = null!;
}
