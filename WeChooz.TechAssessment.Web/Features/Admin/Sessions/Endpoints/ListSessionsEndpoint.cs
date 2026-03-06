using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Common;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Mappings;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class ListSessionsEndpoint : EndpointBaseAsync
    .WithRequest<PagedRequest>
    .WithActionResult<PagedResult<SessionListItemDto>>
{
    private readonly ISessionService _sessionService;

    public ListSessionsEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<PagedResult<SessionListItemDto>>> HandleAsync(
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _sessionService.GetPagedAsync(request.Page, request.PageSize, cancellationToken);
        var dto = new PagedResult<SessionListItemDto>(
            result.Items.Select(s => s.ToListItemDto()).ToList(),
            result.Total,
            result.Page,
            result.PageSize);
        return Ok(dto);
    }
}
