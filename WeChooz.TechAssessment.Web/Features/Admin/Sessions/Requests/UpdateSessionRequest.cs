using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

public record UpdateSessionRequest(
    Guid CourseId,
    DateTime StartDate,
    DeliveryMode DeliveryMode);
