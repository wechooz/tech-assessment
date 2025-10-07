namespace WeChooz.TechAssessment.Web.DTOs;

public record TrainerResponseDto
{
    public int Id { get; init; }
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public IEnumerable<CourseResponseDto> Courses { get; init; } = new List<CourseResponseDto>();
}

public record TrainerCreateRequestDto
{
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
}

public record TrainerUpdateRequestDto
{
    public int Id { get; init; }
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
}
