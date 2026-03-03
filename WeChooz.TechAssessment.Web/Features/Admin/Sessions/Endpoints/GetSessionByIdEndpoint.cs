using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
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
        var dto = ToDetailDto(session);
        return Ok(dto);
    }

    private static SessionDetailDto ToDetailDto(Domain.Entities.Session s)
    {
        var maxCapacity = s.Course?.MaxCapacity ?? 0;
        var participantCount = s.Participants?.Count ?? 0;
        return new SessionDetailDto(
            s.Id,
            s.CourseId,
            s.Course?.Name ?? string.Empty,
            s.StartDate,
            s.DeliveryMode,
            maxCapacity,
            participantCount,
            maxCapacity - participantCount,
            s.CreatedAt,
            s.UpdatedAt);
    }
}
