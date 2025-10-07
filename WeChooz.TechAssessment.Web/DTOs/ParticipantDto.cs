namespace WeChooz.TechAssessment.Web.DTOs;

public record ParticipantResponseDto
{
    public int Id { get; init; }
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
    public IEnumerable<SessionResponseDto> Sessions { get; init; } = new List<SessionResponseDto>();
}

public record ParticipantCreateRequestDto
{
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
}

public record ParticipantUpdateRequestDto
{
    public int Id { get; init; }
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string CompanyName { get; init; } = default!;
}
