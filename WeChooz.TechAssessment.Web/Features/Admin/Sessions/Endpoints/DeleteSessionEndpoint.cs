using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;
using WeChooz.TechAssessment.Web.Cache;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
public class DeleteSessionEndpoint : EndpointBaseAsync
    .WithRequest<DeleteSessionRequest>
    .WithActionResult
{
    private readonly ISessionService _sessionService;
    private readonly IOutputCacheStore _outputCacheStore;

    public DeleteSessionEndpoint(ISessionService sessionService, IOutputCacheStore outputCacheStore)
    {
        _sessionService = sessionService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpDelete("{id:guid}")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult> HandleAsync(DeleteSessionRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _sessionService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        return NoContent();
    }
}
