using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

public record UpdateCourseRequest(
    string Name,
    string ShortDescription,
    string LongDescription,
    int DurationInDays,
    TargetAudience TargetAudience,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName);
