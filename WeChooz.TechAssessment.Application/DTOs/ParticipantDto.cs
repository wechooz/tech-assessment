namespace WeChooz.TechAssessment.Application.DTOs;
public class ParticipantDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public Guid? SessionId { get; set; }
}
