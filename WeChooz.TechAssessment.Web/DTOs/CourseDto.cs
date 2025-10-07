using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.DTOs;

public record CourseResponseDto
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public string ShortDescription { get; init; } = default!;
    public string LongDescriptionMarkdown { get; init; } = default!;
    public int DurationDays { get; init; }
    public Audience TargetAudience { get; init; }
    public int MaxCapacity { get; init; }
    public int TrainerId { get; init; }
    public TrainerResponseDto? Trainer { get; init; }
    public IEnumerable<SessionResponseDto> Sessions { get; init; } = new List<SessionResponseDto>();
}

public record CourseCreateRequestDto
{
    public string Name { get; init; } = default!;
    public string ShortDescription { get; init; } = default!;
    public string LongDescriptionMarkdown { get; init; } = default!;
    public int DurationDays { get; init; }
    public Audience TargetAudience { get; init; }
    public int MaxCapacity { get; init; }
    public int TrainerId { get; init; }
}

public record CourseUpdateRequestDto
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public string ShortDescription { get; init; } = default!;
    public string LongDescriptionMarkdown { get; init; } = default!;
    public int DurationDays { get; init; }
    public Audience TargetAudience { get; init; }
    public int MaxCapacity { get; init; }
    public int TrainerId { get; init; }
}
