namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Dtos;

public record ParticipantDto(
    Guid Id,
    Guid SessionId,
    string LastName,
    string FirstName,
    string Email,
    string CompanyName,
    DateTime CreatedAt);
