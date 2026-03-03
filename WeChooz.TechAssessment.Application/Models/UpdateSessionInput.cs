using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Models;

public record UpdateSessionInput(
    Guid CourseId,
    DateTime StartDate,
    DeliveryMode DeliveryMode);
