namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Dtos;

public record ParticipantDetailDto(
    Guid Id,
    Guid SessionId,
    string LastName,
    string FirstName,
    string Email,
    string CompanyName,
    DateTime CreatedAt);
