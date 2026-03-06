using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Mappings;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "FormationOrSales")]
public class GetSessionByIdEndpoint : EndpointBaseAsync
    .WithRequest<GetSessionByIdRequest>
    .WithActionResult<SessionDetailDto>
{
    private readonly ISessionService _sessionService;

    public GetSessionByIdEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet("{id:guid}")]
    public override async Task<ActionResult<SessionDetailDto>> HandleAsync(GetSessionByIdRequest request, CancellationToken cancellationToken = default)
    {
        var session = await _sessionService.GetByIdAsync(request.Id, cancellationToken);
        if (session is null)
            return NotFound();
        return Ok(session.ToDetailDto());
    }
}
