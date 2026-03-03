using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class ListParticipantsEndpoint : EndpointBaseAsync
    .WithRequest<ListParticipantsRequest>
    .WithActionResult<IEnumerable<ParticipantListItemDto>>
{
    private readonly IParticipantService _participantService;
    private readonly ISessionService _sessionService;

    public ListParticipantsEndpoint(IParticipantService participantService, ISessionService sessionService)
    {
        _participantService = participantService;
        _sessionService = sessionService;
    }

    [HttpGet("{sessionId:guid}/participants")]
    public override async Task<ActionResult<IEnumerable<ParticipantListItemDto>>> HandleAsync(ListParticipantsRequest request, CancellationToken cancellationToken = default)
    {
        var session = await _sessionService.GetByIdAsync(request.SessionId, cancellationToken);
        if (session is null)
            return NotFound();
        var participants = await _participantService.GetBySessionIdAsync(request.SessionId, cancellationToken);
        var dtos = participants.Select(p => new ParticipantListItemDto(
            p.Id,
            p.SessionId,
            p.LastName,
            p.FirstName,
            p.Email,
            p.CompanyName,
            p.CreatedAt));
        return Ok(dtos);
    }
}
