using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

public class GetPublicSessionByIdRequest
{
    [FromRoute]
    public Guid Id { get; set; }
}
