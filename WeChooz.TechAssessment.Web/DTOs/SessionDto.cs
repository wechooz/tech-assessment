using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.DTOs;

public record SessionResponseDto
{
    public int Id { get; init; }
    public int CourseId { get; init; }
    public CourseResponseDto? Course { get; init; }
    public DateTime StartDate { get; init; }
    public SessionMode Mode { get; init; }
    public IEnumerable<ParticipantResponseDto> Participants { get; init; } = new List<ParticipantResponseDto>();
    public int AvailableSpots { get; init; }
    public bool IsFull { get; init; }
}

public record SessionCreateRequestDto
{
    public int CourseId { get; init; }
    public DateTime StartDate { get; init; }
    public SessionMode Mode { get; init; }
}

public record SessionUpdateRequestDto
{
    public int Id { get; init; }
    public int CourseId { get; init; }
    public DateTime StartDate { get; init; }
    public SessionMode Mode { get; init; }
}

public record SessionEnrollmentRequestDto
{
    public int SessionId { get; init; }
    public int ParticipantId { get; init; }
}
