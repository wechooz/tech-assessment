namespace WeChooz.TechAssessment.Application.DTOs;

public class SessionSearchRequest
{
    public string? SearchQuery { get; set; }
    public string? TargetAudience { get; set; }
    public string? DeliveryMode { get; set; }
    public string? DateFilter { get; set; }
    public DateTime? DateValue { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class SessionSearchResult
{
    public IEnumerable<SessionDto> Sessions { get; set; } = new List<SessionDto>();
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}