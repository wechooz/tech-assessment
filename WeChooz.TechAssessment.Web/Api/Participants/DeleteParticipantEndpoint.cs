using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants/{id:int}")]
[Tags("Participants")]
public class DeleteParticipantEndpoint : EndpointBaseAsync.WithRequest<DeleteParticipantRequest>.WithActionResult
{
    private readonly IParticipantService _participantService;

    public DeleteParticipantEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpDelete]
    public override async Task<ActionResult> HandleAsync([FromRoute] DeleteParticipantRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _participantService.DeleteParticipantAsync(request.Id);
        return deleted ? NoContent() : NotFound();
    }
}
