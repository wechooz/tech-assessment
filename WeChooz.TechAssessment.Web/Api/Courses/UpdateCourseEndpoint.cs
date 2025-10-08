using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses/{id:int}")]
[Tags("Courses")]
public class UpdateCourseEndpoint : EndpointBaseAsync.WithRequest<UpdateCourseRequest>.WithActionResult
{
    private readonly ICourseService _courseService;

    public UpdateCourseEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpPut]
    public override async Task<ActionResult> HandleAsync([FromRoute] UpdateCourseRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = new Course
            {
                Id = request.Id,
                Name = request.Name,
                ShortDescription = request.ShortDescription,
                LongDescriptionMarkdown = request.LongDescriptionMarkdown,
                DurationDays = request.DurationDays,
                TargetAudience = request.TargetAudience,
                MaxCapacity = request.MaxCapacity,
                TrainerId = request.TrainerId
            };

            var updated = await _courseService.UpdateCourseAsync(course);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
