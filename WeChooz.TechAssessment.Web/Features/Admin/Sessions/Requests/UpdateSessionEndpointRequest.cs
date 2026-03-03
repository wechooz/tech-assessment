using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

public class UpdateSessionEndpointRequest
{
    [FromRoute]
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public DeliveryMode DeliveryMode { get; set; }
}
