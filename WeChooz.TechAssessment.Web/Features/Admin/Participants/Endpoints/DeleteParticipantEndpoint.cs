using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;
using WeChooz.TechAssessment.Web.Cache;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class DeleteParticipantEndpoint : EndpointBaseAsync
    .WithRequest<DeleteParticipantRequest>
    .WithActionResult
{
    private readonly IParticipantService _participantService;
    private readonly IOutputCacheStore _outputCacheStore;

    public DeleteParticipantEndpoint(IParticipantService participantService, IOutputCacheStore outputCacheStore)
    {
        _participantService = participantService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpDelete("{sessionId:guid}/participants/{id:guid}")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult> HandleAsync(DeleteParticipantRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _participantService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        return NoContent();
    }
}
