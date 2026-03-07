using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Mappings;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Endpoints;

[Route("_api/public/sessions")]
public class ListPublicSessionsEndpoint : EndpointBaseAsync
    .WithRequest<ListPublicSessionsRequest>
    .WithActionResult<PagedResult<PublicSessionListItemDto>>
{
    private readonly ISessionService _sessionService;

    public ListPublicSessionsEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    [OutputCache(PolicyName = "PublicSessions")]
    public override async Task<ActionResult<PagedResult<PublicSessionListItemDto>>> HandleAsync(
        [FromQuery] ListPublicSessionsRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _sessionService.GetPagedFilteredAsync(
            request.Audience,
            request.DeliveryMode,
            request.FromDate,
            request.ToDate,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dto = new PagedResult<PublicSessionListItemDto>(
            result.Items.Select(s => s.ToListItemDto()).ToList(),
            result.Total,
            result.Page,
            result.PageSize);

        return Ok(dto);
    }
}
