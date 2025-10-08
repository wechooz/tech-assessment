using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses")]
[Tags("Courses")]
public class GetAllCoursesEndpoint : EndpointBaseAsync.WithoutRequest.WithActionResult<IEnumerable<CourseResponseDto>>
{
    private readonly ICourseService _courseService;

    public GetAllCoursesEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<CourseResponseDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _courseService.GetAllCoursesAsync();
        return Ok(courses.Select(c => c.ToDto()));
    }
}
