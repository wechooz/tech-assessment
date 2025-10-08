using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.ApiModels;


public class GetCourseByIdRequest
{
    public int Id { get; set; }
}

public class CreateCourseRequest
{
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescriptionMarkdown { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public Audience TargetAudience { get; set; }
    public int MaxCapacity { get; set; }
    public int TrainerId { get; set; }
}

public class UpdateCourseRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescriptionMarkdown { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public Audience TargetAudience { get; set; }
    public int MaxCapacity { get; set; }
    public int TrainerId { get; set; }
}

public class DeleteCourseRequest
{
    public int Id { get; set; }
}

public class SearchCoursesRequest
{
    public string? Q { get; set; }
}

public class CheckCourseAvailabilityRequest
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
}

public class CourseAvailabilityResponse
{
    public int CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsAvailable { get; set; }
}
