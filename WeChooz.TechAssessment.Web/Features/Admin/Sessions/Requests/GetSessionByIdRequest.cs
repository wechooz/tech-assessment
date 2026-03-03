using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

public class GetSessionByIdRequest
{
    [FromRoute]
    public Guid Id { get; set; }
}
