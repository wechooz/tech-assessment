using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
public class CreateSessionEndpoint : EndpointBaseAsync
    .WithRequest<CreateSessionRequest>
    .WithActionResult<SessionDetailDto>
{
    private readonly ISessionService _sessionService;

    public CreateSessionEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override async Task<ActionResult<SessionDetailDto>> HandleAsync([FromBody] CreateSessionRequest request, CancellationToken cancellationToken = default)
    {
        var input = new CreateSessionInput(request.CourseId, request.StartDate, request.DeliveryMode);
        var session = await _sessionService.CreateAsync(input, cancellationToken);
        var withCourse = await _sessionService.GetByIdAsync(session.Id, cancellationToken);
        var dto = withCourse is not null
            ? ToDetailDto(withCourse)
            : ToDetailDtoMinimal(session);
        return Created($"_api/admin/sessions/{session.Id}", dto);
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

    private static SessionDetailDto ToDetailDtoMinimal(Domain.Entities.Session s) =>
        new(s.Id, s.CourseId, string.Empty, s.StartDate, s.DeliveryMode, 0, 0, 0, s.CreatedAt, s.UpdatedAt);
}
