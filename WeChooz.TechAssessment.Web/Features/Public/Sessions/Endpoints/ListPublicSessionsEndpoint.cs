using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Mappings;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Endpoints;

[Route("_api/public/sessions")]
public class ListPublicSessionsEndpoint : EndpointBaseAsync
    .WithRequest<ListPublicSessionsRequest>
    .WithActionResult<IEnumerable<PublicSessionListItemDto>>
{
    private readonly ISessionService _sessionService;

    public ListPublicSessionsEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    [OutputCache(PolicyName = "PublicSessions")]
    public override async Task<ActionResult<IEnumerable<PublicSessionListItemDto>>> HandleAsync([FromQuery] ListPublicSessionsRequest request, CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetFilteredAsync(
            request.Audience,
            request.DeliveryMode,
            request.FromDate,
            request.ToDate,
            cancellationToken);
        return Ok(sessions.Select(s => s.ToListItemDto()));
    }
}
