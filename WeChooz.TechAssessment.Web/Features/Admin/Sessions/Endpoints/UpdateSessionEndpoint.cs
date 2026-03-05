using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Cache;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Mappings;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Endpoints;

[Route("_api/admin/sessions")]
[Authorize(Policy = "Formation")]
public class UpdateSessionEndpoint : EndpointBaseAsync
    .WithRequest<UpdateSessionRequest>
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
    public override async Task<ActionResult<SessionDetailDto>> HandleAsync([FromBody] UpdateSessionRequest request, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(HttpContext.Request.RouteValues["id"]?.ToString(), out var id))
            return BadRequest();
        var input = new UpdateSessionInput(request.CourseId, request.StartDate, request.DeliveryMode);
        var session = await _sessionService.UpdateAsync(id, input, cancellationToken);
        if (session is null)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        var withCourse = await _sessionService.GetByIdAsync(session.Id, cancellationToken);
        var dto = withCourse is not null ? withCourse.ToDetailDto() : session.ToDetailDtoMinimal();
        return Ok(dto);
    }
}
