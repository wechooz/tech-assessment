using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses/search")]
[Tags("Courses")]
public class SearchCoursesEndpoint : EndpointBaseAsync.WithRequest<SearchCoursesRequest>.WithActionResult<IEnumerable<CourseResponseDto>>
{
    private readonly ICourseService _courseService;

    public SearchCoursesEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<CourseResponseDto>>> HandleAsync([FromQuery] SearchCoursesRequest request, CancellationToken cancellationToken = default)
    {
        var courses = await _courseService.SearchCoursesAsync(request.Q ?? "");
        return Ok(courses.Select(c => c.ToDto()));
    }
}
