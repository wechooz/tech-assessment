using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
public class UpdateSessionEndpoint : EndpointBaseAsync
    .WithRequest<UpdateSessionEndpointRequest>
    .WithActionResult<SessionDetailDto>
{
    private readonly ISessionService _sessionService;
    private readonly IOutputCacheStore _outputCacheStore;

    public UpdateSessionEndpoint(ISessionService sessionService, IOutputCacheStore outputCacheStore)
    {
        _sessionService = sessionService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpPut("{id:guid}")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult<SessionDetailDto>> HandleAsync(UpdateSessionEndpointRequest request, CancellationToken cancellationToken = default)
    {
        var input = new UpdateSessionInput(request.CourseId, request.StartDate, request.DeliveryMode);
        var session = await _sessionService.UpdateAsync(request.Id, input, cancellationToken);
        if (session is null)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync("public-sessions", cancellationToken);
        var withCourse = await _sessionService.GetByIdAsync(session.Id, cancellationToken);
        var dto = withCourse is not null
            ? ToDetailDto(withCourse)
            : ToDetailDtoMinimal(session);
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

    private static SessionDetailDto ToDetailDtoMinimal(Domain.Entities.Session s) =>
        new(s.Id, s.CourseId, string.Empty, s.StartDate, s.DeliveryMode, 0, 0, 0, s.CreatedAt, s.UpdatedAt);
}
