using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
public class DeleteSessionEndpoint : EndpointBaseAsync
    .WithRequest<DeleteSessionRequest>
    .WithActionResult
{
    private readonly ISessionService _sessionService;

    public DeleteSessionEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpDelete("{id:guid}")]
    [ValidateAntiForgeryToken]
    public override async Task<ActionResult> HandleAsync(DeleteSessionRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _sessionService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
