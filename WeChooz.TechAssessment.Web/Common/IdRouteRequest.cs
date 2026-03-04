using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Common;

public abstract class IdRouteRequest
{
    [FromRoute]
    public Guid Id { get; set; }
}
