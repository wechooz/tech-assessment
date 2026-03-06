using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Mappings;

internal static class SessionMappings
{
    internal static SessionDetailDto ToDetailDto(this Domain.Entities.Session s)
    {
        var maxCapacity = s.Course?.MaxCapacity ?? 0;
        var participantCount = s.Participants?.Count ?? 0;
        return new SessionDetailDto(
            s.Id,
            s.CourseId,
            s.Course?.Name ?? string.Empty,
            s.StartDate,
            s.DeliveryMode,
            maxCapacity,
            participantCount,
            maxCapacity - participantCount,
            s.CreatedAt,
            s.UpdatedAt);
    }

    internal static SessionDetailDto ToDetailDtoMinimal(this Domain.Entities.Session s) =>
        new(s.Id, s.CourseId, string.Empty, s.StartDate, s.DeliveryMode, 0, 0, 0, s.CreatedAt, s.UpdatedAt);

    internal static SessionListItemDto ToListItemDto(this Domain.Entities.Session s)
    {
        var maxCapacity = s.Course?.MaxCapacity ?? 0;
        var participantCount = s.Participants?.Count ?? 0;
        return new SessionListItemDto(
            s.Id,
            s.CourseId,
            s.Course?.Name ?? string.Empty,
            s.StartDate,
            s.DeliveryMode,
            maxCapacity,
            maxCapacity - participantCount,
            s.CreatedAt,
            s.UpdatedAt);
    }
}
