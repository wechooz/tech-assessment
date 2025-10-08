using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{id:int}")]
[Tags("Sessions")]
public class DeleteSessionEndpoint : EndpointBaseAsync.WithRequest<DeleteSessionRequest>.WithActionResult
{
    private readonly ISessionService _sessionService;

    public DeleteSessionEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpDelete]
    public override async Task<ActionResult> HandleAsync([FromRoute] DeleteSessionRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _sessionService.DeleteSessionAsync(request.Id);
        return deleted ? NoContent() : NotFound();
    }
}
