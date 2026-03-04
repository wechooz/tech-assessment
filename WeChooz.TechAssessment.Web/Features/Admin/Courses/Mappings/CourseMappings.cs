using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Mappings;

internal static class CourseMappings
{
    internal static CourseDetailDto ToDetailDto(this Domain.Entities.Course c) => new(
        c.Id,
        c.Name,
        c.ShortDescription,
        c.LongDescription,
        c.DurationInDays,
        c.TargetAudience,
        c.MaxCapacity,
        c.TrainerFirstName,
        c.TrainerLastName,
        c.CreatedAt,
        c.UpdatedAt);

    internal static CourseListItemDto ToListItemDto(this Domain.Entities.Course c) => new(
        c.Id,
        c.Name,
        c.ShortDescription,
        c.DurationInDays,
        c.TargetAudience,
        c.MaxCapacity,
        c.TrainerFirstName,
        c.TrainerLastName);
}
