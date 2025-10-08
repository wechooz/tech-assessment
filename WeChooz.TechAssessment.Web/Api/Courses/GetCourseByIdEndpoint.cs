using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses/{id:int}")]
[Tags("Courses")]
public class GetCourseByIdEndpoint : EndpointBaseAsync.WithRequest<GetCourseByIdRequest>.WithActionResult<CourseResponseDto>
{
    private readonly ICourseService _courseService;

    public GetCourseByIdEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<CourseResponseDto>> HandleAsync([FromRoute] GetCourseByIdRequest request, CancellationToken cancellationToken = default)
    {
        var course = await _courseService.GetCourseByIdAsync(request.Id);
        return course is not null ? Ok(course.ToDto()) : NotFound();
    }
}
