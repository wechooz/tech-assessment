using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Mappings;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class ListCoursesEndpoint : EndpointBaseAsync
    .WithoutRequest
    .WithActionResult<IEnumerable<CourseListItemDto>>
{
    private readonly ICourseService _courseService;

    public ListCoursesEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<CourseListItemDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _courseService.GetAllAsync(cancellationToken);
        return Ok(courses.Select(c => c.ToListItemDto()));
    }
}
