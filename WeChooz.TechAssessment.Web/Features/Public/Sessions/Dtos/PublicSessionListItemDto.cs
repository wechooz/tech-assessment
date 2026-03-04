using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;

public record PublicSessionListItemDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    string ShortDescription,
    TargetAudience TargetAudience,
    DateTime StartDate,
    int DurationInDays,
    DeliveryMode DeliveryMode,
    int MaxCapacity,
    int RemainingCapacity,
    string TrainerFirstName,
    string TrainerLastName);
