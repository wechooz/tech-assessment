using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;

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
        var dtos = courses.Select(c => new CourseListItemDto(
            c.Id,
            c.Name,
            c.ShortDescription,
            c.DurationInDays,
            c.TargetAudience,
            c.MaxCapacity,
            c.TrainerFirstName,
            c.TrainerLastName));
        return Ok(dtos);
    }
}
