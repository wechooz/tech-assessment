using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions")]
[Tags("Sessions")]
public class GetAllSessionsEndpoint : EndpointBaseAsync.WithoutRequest.WithActionResult<IEnumerable<SessionResponseDto>>
{
    private readonly ISessionService _sessionService;

    public GetAllSessionsEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<SessionResponseDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetAllSessionsAsync();
        return Ok(sessions.Select(s => s.ToDto()));
    }
}
