using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

public class UpdateSessionRequest
{
    [FromRoute]
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public DeliveryMode DeliveryMode { get; set; }
}
