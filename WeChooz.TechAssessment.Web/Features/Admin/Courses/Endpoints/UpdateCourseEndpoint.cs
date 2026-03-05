using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Cache;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Mappings;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class UpdateCourseEndpoint : EndpointBaseAsync
    .WithRequest<UpdateCourseRequest>
    .WithActionResult<CourseDetailDto>
{
    private readonly ICourseService _courseService;
    private readonly IOutputCacheStore _outputCacheStore;

    public UpdateCourseEndpoint(ICourseService courseService, IOutputCacheStore outputCacheStore)
    {
        _courseService = courseService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpPut("{id:guid}")]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult<CourseDetailDto>> HandleAsync([FromBody] UpdateCourseRequest request, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(HttpContext.Request.RouteValues["id"]?.ToString(), out var id))
            return BadRequest();
        var input = new UpdateCourseInput(
            request.Name,
            request.ShortDescription,
            request.LongDescription,
            request.DurationInDays,
            request.TargetAudience,
            request.MaxCapacity,
            request.TrainerFirstName,
            request.TrainerLastName);
        var course = await _courseService.UpdateAsync(id, input, cancellationToken);
        if (course is null)
            return NotFound();
        await _outputCacheStore.EvictByTagAsync(CacheTags.PublicSessions, cancellationToken);
        return Ok(course.ToDetailDto());
    }
}
