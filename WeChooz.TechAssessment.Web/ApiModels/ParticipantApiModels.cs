namespace WeChooz.TechAssessment.Web.ApiModels;

public class GetParticipantByIdRequest
{
    public int Id { get; set; }
}

public class CreateParticipantRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}

public class UpdateParticipantRequest
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}

public class DeleteParticipantRequest
{
    public int Id { get; set; }
}

public class SearchParticipantsRequest
{
    public string? Q { get; set; }
}

public class GetParticipantsByCompanyRequest
{
    public string CompanyName { get; set; } = string.Empty;
}

public class GetParticipantSessionsRequest
{
    public int Id { get; set; }
}

public class CheckEmailAvailabilityRequest
{
    public string Email { get; set; } = string.Empty;
    public int? ExcludeId { get; set; }
}

public class EmailAvailabilityResponse
{
    public string Email { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}
