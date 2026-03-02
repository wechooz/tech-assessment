namespace WeChooz.TechAssessment.Web.Models;

public sealed record ParticipantDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string CompanyName
);

public sealed record ParticipantCreateDto(
    string FirstName,
    string LastName,
    string Email,
    string CompanyName
);