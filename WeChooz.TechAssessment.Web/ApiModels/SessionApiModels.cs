using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.ApiModels;

public class GetSessionByIdRequest
{
    public int Id { get; set; }
}

public class CreateSessionRequest
{
    public int CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public SessionMode Mode { get; set; }
}

public class UpdateSessionRequest
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public SessionMode Mode { get; set; }
}

public class DeleteSessionRequest
{
    public int Id { get; set; }
}

public class EnrollParticipantRequest
{
    public int SessionId { get; set; }
    public int ParticipantId { get; set; }
}

public class UnenrollParticipantRequest
{
    public int SessionId { get; set; }
    public int ParticipantId { get; set; }
}

public class GetSessionAvailabilityRequest
{
    public int Id { get; set; }
}

public class GetSessionsByDateRangeRequest
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class SessionAvailabilityResponse
{
    public int SessionId { get; set; }
    public bool IsFull { get; set; }
    public int AvailableSpots { get; set; }
}

public class EnrollmentResponse
{
    public string Message { get; set; } = string.Empty;
}
