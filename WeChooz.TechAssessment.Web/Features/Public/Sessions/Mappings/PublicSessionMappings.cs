using WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Mappings;

internal static class PublicSessionMappings
{
    internal static PublicSessionDetailDto ToDetailDto(this Domain.Entities.Session s)
    {
        var course = s.Course;
        var maxCapacity = course?.MaxCapacity ?? 0;
        var participantCount = s.Participants?.Count ?? 0;
        return new PublicSessionDetailDto(
            s.Id,
            s.CourseId,
            course?.Name ?? string.Empty,
            course?.ShortDescription ?? string.Empty,
            course?.LongDescription ?? string.Empty,
            course?.TargetAudience ?? Domain.Enums.TargetAudience.Elu,
            s.StartDate,
            course?.DurationInDays ?? 0,
            s.DeliveryMode,
            maxCapacity,
            maxCapacity - participantCount,
            course?.TrainerFirstName ?? string.Empty,
            course?.TrainerLastName ?? string.Empty,
            s.CreatedAt,
            s.UpdatedAt);
    }

    internal static PublicSessionListItemDto ToListItemDto(this Domain.Entities.Session s)
    {
        var course = s.Course;
        var maxCapacity = course?.MaxCapacity ?? 0;
        var participantCount = s.Participants?.Count ?? 0;
        return new PublicSessionListItemDto(
            s.Id,
            s.CourseId,
            course?.Name ?? string.Empty,
            course?.ShortDescription ?? string.Empty,
            course?.TargetAudience ?? Domain.Enums.TargetAudience.Elu,
            s.StartDate,
            course?.DurationInDays ?? 0,
            s.DeliveryMode,
            maxCapacity,
            maxCapacity - participantCount,
            course?.TrainerFirstName ?? string.Empty,
            course?.TrainerLastName ?? string.Empty);
    }
}
