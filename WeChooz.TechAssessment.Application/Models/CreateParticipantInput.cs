namespace WeChooz.TechAssessment.Application.Models;

public record CreateParticipantInput(
    string LastName,
    string FirstName,
    string Email,
    string CompanyName);
