namespace WeChooz.TechAssessment.Application.DTOs;
public class SessionParticipantDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid ParticipantId { get; set; }
    public string Status { get; set; } = string.Empty;

    public string SessionName { get; set; } = string.Empty;
    public DateTime SessionStartDate { get; set; }
    public string ParticipantFirstName { get; set; } = string.Empty;
    public string ParticipantLastName { get; set; } = string.Empty;
    public string ParticipantEmail { get; set; } = string.Empty;
    public string ParticipantCompany { get; set; } = string.Empty;
}