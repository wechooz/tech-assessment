using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses/{id:int}/availability")]
[Tags("Courses")]
public class CheckCourseAvailabilityEndpoint : EndpointBaseAsync.WithRequest<CheckCourseAvailabilityRequest>.WithActionResult<CourseAvailabilityResponse>
{
    private readonly ICourseService _courseService;

    public CheckCourseAvailabilityEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<CourseAvailabilityResponse>> HandleAsync([FromRoute] CheckCourseAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _courseService.IsCourseAvailableForSessionAsync(request.Id, request.StartDate);
        var response = new CourseAvailabilityResponse
        {
            CourseId = request.Id,
            StartDate = request.StartDate,
            IsAvailable = isAvailable
        };
        return Ok(response);
    }
}
