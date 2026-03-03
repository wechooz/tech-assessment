using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class CreateParticipantEndpoint : EndpointBaseAsync
    .WithRequest<CreateParticipantEndpointRequest>
    .WithActionResult<ParticipantDetailDto>
{
    private readonly IParticipantService _participantService;

    public CreateParticipantEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpPost("{sessionId:guid}/participants")]
    [ValidateAntiForgeryToken]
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
        return Created($"_api/admin/sessions/{request.SessionId}/participants/{participant.Id}", dto);
    }
}
