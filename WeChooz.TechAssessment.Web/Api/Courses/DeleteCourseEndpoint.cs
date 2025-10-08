using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Courses;

[Route("api/courses/{id:int}")]
[Tags("Courses")]
public class DeleteCourseEndpoint : EndpointBaseAsync.WithRequest<DeleteCourseRequest>.WithActionResult
{
    private readonly ICourseService _courseService;

    public DeleteCourseEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpDelete]
    public override async Task<ActionResult> HandleAsync([FromRoute] DeleteCourseRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var deleted = await _courseService.DeleteCourseAsync(request.Id);
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
