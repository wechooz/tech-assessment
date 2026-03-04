using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;
using WeChooz.TechAssessment.Web.Filters;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class CreateCourseEndpoint : EndpointBaseAsync
    .WithRequest<CreateCourseRequest>
    .WithActionResult<CourseDetailDto>
{
    private readonly ICourseService _courseService;
    private readonly IOutputCacheStore _outputCacheStore;

    public CreateCourseEndpoint(ICourseService courseService, IOutputCacheStore outputCacheStore)
    {
        _courseService = courseService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpPost]
    [ValidateAntiForgeryTokenUnlessDev]
    public override async Task<ActionResult<CourseDetailDto>> HandleAsync([FromBody] CreateCourseRequest request, CancellationToken cancellationToken = default)
    {
        var input = new CreateCourseInput(
            request.Name,
            request.ShortDescription,
            request.LongDescription,
            request.DurationInDays,
            request.TargetAudience,
            request.MaxCapacity,
            request.TrainerFirstName,
            request.TrainerLastName);
        var course = await _courseService.CreateAsync(input, cancellationToken);
        var dto = ToDetailDto(course);
        await _outputCacheStore.EvictByTagAsync("public-sessions", cancellationToken);
        return Created($"_api/admin/courses/{course.Id}", dto);
    }

    private static CourseDetailDto ToDetailDto(Domain.Entities.Course c) => new(
        c.Id,
        c.Name,
        c.ShortDescription,
        c.LongDescription,
        c.DurationInDays,
        c.TargetAudience,
        c.MaxCapacity,
        c.TrainerFirstName,
        c.TrainerLastName,
        c.CreatedAt,
        c.UpdatedAt);
}
