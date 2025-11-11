namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record ParticipantAdminDetailRow(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string? CompanyName,
    string? AdminNote,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int EnrollmentCount,
    DateTime? LastSessionStartDate,
    string? LastSessionTitle);
