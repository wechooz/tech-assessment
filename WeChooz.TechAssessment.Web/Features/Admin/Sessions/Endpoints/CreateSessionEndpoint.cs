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
public class CreateSessionEndpoint : EndpointBaseAsync
    .WithRequest<CreateSessionRequest>
    .WithActionResult<SessionDetailDto>
{
    private readonly ISessionService _sessionService;
    private readonly IOutputCacheStore _outputCacheStore;

    public CreateSessionEndpoint(ISessionService sessionService, IOutputCacheStore outputCacheStore)
    {
        _sessionService = sessionService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpPost]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult<SessionDetailDto>> HandleAsync([FromBody] CreateSessionRequest request, CancellationToken cancellationToken = default)
    {
        var input = new CreateSessionInput(request.CourseId, request.StartDate, request.DeliveryMode);
        var session = await _sessionService.CreateAsync(input, cancellationToken);
        var withCourse = await _sessionService.GetByIdAsync(session.Id, cancellationToken);
        var dto = withCourse is not null ? withCourse.ToDetailDto() : session.ToDetailDtoMinimal();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        return Created($"_api/admin/sessions/{session.Id}", dto);
    }
}
