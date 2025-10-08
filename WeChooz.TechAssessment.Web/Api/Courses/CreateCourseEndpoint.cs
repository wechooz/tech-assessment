using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses")]
[Tags("Courses")]
public class CreateCourseEndpoint : EndpointBaseAsync.WithRequest<CreateCourseRequest>.WithActionResult<CourseResponseDto>
{
    private readonly ICourseService _courseService;

    public CreateCourseEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpPost]
    public override async Task<ActionResult<CourseResponseDto>> HandleAsync([FromBody] CreateCourseRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = new Course
            {
                Name = request.Name,
                ShortDescription = request.ShortDescription,
                LongDescriptionMarkdown = request.LongDescriptionMarkdown,
                DurationDays = request.DurationDays,
                TargetAudience = request.TargetAudience,
                MaxCapacity = request.MaxCapacity,
                TrainerId = request.TrainerId
            };

            var createdCourse = await _courseService.CreateCourseAsync(course);
            return CreatedAtAction(nameof(GetCourseByIdEndpoint), new { id = createdCourse.Id }, createdCourse.ToDto());
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
