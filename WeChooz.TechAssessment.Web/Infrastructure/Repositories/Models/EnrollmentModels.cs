namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record EnrollmentRequestData(string FirstName, string LastName, string Email, string? CompanyName);

internal enum EnrollmentStatus
{
    Success,
    AlreadyEnrolled,
    SessionNotFound,
    NoSeatsAvailable
}

internal sealed record EnrollmentOperationResult(EnrollmentStatus Status, int ParticipantId, int SeatsLeft);
