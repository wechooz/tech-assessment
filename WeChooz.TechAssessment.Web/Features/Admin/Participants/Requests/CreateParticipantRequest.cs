namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

public record CreateParticipantRequest(
    string LastName,
    string FirstName,
    string Email,
    string CompanyName);
