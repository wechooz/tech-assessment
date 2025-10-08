using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/by-date-range")]
[Tags("Sessions")]
public class GetSessionsByDateRangeEndpoint : EndpointBaseAsync.WithRequest<GetSessionsByDateRangeRequest>.WithActionResult<IEnumerable<SessionResponseDto>>
{
    private readonly ISessionService _sessionService;

    public GetSessionsByDateRangeEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<SessionResponseDto>>> HandleAsync([FromQuery] GetSessionsByDateRangeRequest request, CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetSessionsByDateRangeAsync(request.StartDate, request.EndDate);
        return Ok(sessions.Select(s => s.ToDto()));
    }
}
