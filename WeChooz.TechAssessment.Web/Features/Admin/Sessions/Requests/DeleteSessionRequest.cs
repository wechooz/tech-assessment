using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

public class DeleteSessionRequest
{
    [FromRoute]
    public Guid Id { get; set; }
}
