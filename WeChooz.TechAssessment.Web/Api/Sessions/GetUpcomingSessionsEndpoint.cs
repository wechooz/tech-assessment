using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/upcoming")]
[Tags("Sessions")]
public class GetUpcomingSessionsEndpoint : EndpointBaseAsync.WithoutRequest.WithActionResult<IEnumerable<SessionResponseDto>>
{
    private readonly ISessionService _sessionService;

    public GetUpcomingSessionsEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<SessionResponseDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetUpcomingSessionsAsync();
        return Ok(sessions.Select(s => s.ToDto()));
    }
}
