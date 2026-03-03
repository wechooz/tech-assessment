using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class GetCourseByIdEndpoint : EndpointBaseAsync
    .WithRequest<GetCourseByIdRequest>
    .WithActionResult<CourseDetailDto>
{
    private readonly ICourseService _courseService;

    public GetCourseByIdEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet("{id:guid}")]
    public override async Task<ActionResult<CourseDetailDto>> HandleAsync(GetCourseByIdRequest request, CancellationToken cancellationToken = default)
    {
        var course = await _courseService.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
            return NotFound();
        var dto = ToDetailDto(course);
        return Ok(dto);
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
