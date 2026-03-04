using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class CreateParticipantEndpoint : EndpointBaseAsync
    .WithRequest<CreateParticipantEndpointRequest>
    .WithActionResult<ParticipantDetailDto>
{
    private readonly IParticipantService _participantService;
    private readonly IOutputCacheStore _outputCacheStore;

    public CreateParticipantEndpoint(IParticipantService participantService, IOutputCacheStore outputCacheStore)
    {
        _participantService = participantService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpPost("{sessionId:guid}/participants")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult<ParticipantDetailDto>> HandleAsync(CreateParticipantEndpointRequest request, CancellationToken cancellationToken = default)
    {
        var input = new CreateParticipantInput(
            request.LastName,
            request.FirstName,
            request.Email,
            request.CompanyName);
        var participant = await _participantService.CreateAsync(request.SessionId, input, cancellationToken);
        var dto = new ParticipantDetailDto(
            participant.Id,
            participant.SessionId,
            participant.LastName,
            participant.FirstName,
            participant.Email,
            participant.CompanyName,
            participant.CreatedAt);
        await _outputCacheStore.EvictByTagAsync("public-sessions", cancellationToken);
        return Created($"_api/admin/sessions/{request.SessionId}/participants/{participant.Id}", dto);
    }
}
