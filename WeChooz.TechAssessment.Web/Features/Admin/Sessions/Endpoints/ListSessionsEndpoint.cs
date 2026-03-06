using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Mappings;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class ListSessionsEndpoint : EndpointBaseAsync
    .WithoutRequest
    .WithActionResult<IEnumerable<SessionListItemDto>>
{
    private readonly ISessionService _sessionService;
    private readonly IParticipantRepository _participantRepository;

    public ListSessionsEndpoint(ISessionService sessionService, IParticipantRepository participantRepository)
    {
        _sessionService = sessionService;
        _participantRepository = participantRepository;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<SessionListItemDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetAllAsync(cancellationToken);
        var dtos = new List<SessionListItemDto>();
        foreach (var s in sessions)
        {
            var count = await _participantRepository.CountBySessionIdAsync(s.Id, cancellationToken);
            dtos.Add(s.ToListItemDto(count));
        }
        return Ok(dtos);
    }
}
