using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;

public record PublicSessionDetailDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    string ShortDescription,
    string LongDescription,
    TargetAudience TargetAudience,
    DateTime StartDate,
    int DurationInDays,
    DeliveryMode DeliveryMode,
    int MaxCapacity,
    int RemainingCapacity,
    string TrainerFirstName,
    string TrainerLastName,
    DateTime CreatedAt,
    DateTime UpdatedAt);
