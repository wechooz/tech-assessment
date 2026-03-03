using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

public class UpdateCourseEndpointRequest
{
    [FromRoute]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public int DurationInDays { get; set; }
    public TargetAudience TargetAudience { get; set; }
    public int MaxCapacity { get; set; }
    public string TrainerFirstName { get; set; } = string.Empty;
    public string TrainerLastName { get; set; } = string.Empty;
}
