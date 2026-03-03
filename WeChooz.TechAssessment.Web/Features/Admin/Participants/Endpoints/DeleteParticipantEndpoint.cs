using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class DeleteParticipantEndpoint : EndpointBaseAsync
    .WithRequest<DeleteParticipantRequest>
    .WithActionResult
{
    private readonly IParticipantService _participantService;

    public DeleteParticipantEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpDelete("{sessionId:guid}/participants/{id:guid}")]
    [ValidateAntiForgeryToken]
    public override async Task<ActionResult> HandleAsync(DeleteParticipantRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _participantService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
