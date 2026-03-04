using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;
using WeChooz.TechAssessment.Web.Cache;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class DeleteCourseEndpoint : EndpointBaseAsync
    .WithRequest<DeleteCourseRequest>
    .WithActionResult
{
    private readonly ICourseService _courseService;
    private readonly IOutputCacheStore _outputCacheStore;

    public DeleteCourseEndpoint(ICourseService courseService, IOutputCacheStore outputCacheStore)
    {
        _courseService = courseService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpDelete("{id:guid}")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult> HandleAsync(DeleteCourseRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _courseService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        return NoContent();
    }
}
