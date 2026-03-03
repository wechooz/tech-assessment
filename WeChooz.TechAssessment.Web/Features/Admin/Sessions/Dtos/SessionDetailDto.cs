using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;

public record SessionDetailDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    DateTime StartDate,
    DeliveryMode DeliveryMode,
    int MaxCapacity,
    int ParticipantCount,
    int RemainingCapacity,
    DateTime CreatedAt,
    DateTime UpdatedAt);
