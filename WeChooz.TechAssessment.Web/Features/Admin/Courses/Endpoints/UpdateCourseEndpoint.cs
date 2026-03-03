using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class UpdateCourseEndpoint : EndpointBaseAsync
    .WithRequest<UpdateCourseEndpointRequest>
    .WithActionResult<CourseDetailDto>
{
    private readonly ICourseService _courseService;

    public UpdateCourseEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpPut("{id:guid}")]
    [ValidateAntiForgeryToken]
    public override async Task<ActionResult<CourseDetailDto>> HandleAsync(UpdateCourseEndpointRequest request, CancellationToken cancellationToken = default)
    {
        var input = new UpdateCourseInput(
            request.Name,
            request.ShortDescription,
            request.LongDescription,
            request.DurationInDays,
            request.TargetAudience,
            request.MaxCapacity,
            request.TrainerFirstName,
            request.TrainerLastName);
        var course = await _courseService.UpdateAsync(request.Id, input, cancellationToken);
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
