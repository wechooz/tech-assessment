using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;

public record CourseDetailDto(
    Guid Id,
    string Name,
    string ShortDescription,
    string LongDescription,
    int DurationInDays,
    TargetAudience TargetAudience,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName,
    DateTime CreatedAt,
    DateTime UpdatedAt);
