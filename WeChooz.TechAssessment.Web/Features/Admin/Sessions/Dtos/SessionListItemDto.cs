using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;

public record SessionListItemDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    DateTime StartDate,
    DeliveryMode DeliveryMode,
    int MaxCapacity,
    int RemainingCapacity,
    DateTime CreatedAt,
    DateTime UpdatedAt);
