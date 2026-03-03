using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Models;

public record CreateSessionInput(
    Guid CourseId,
    DateTime StartDate,
    DeliveryMode DeliveryMode);
