using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class DeleteCourseEndpoint : EndpointBaseAsync
    .WithRequest<DeleteCourseRequest>
    .WithActionResult
{
    private readonly ICourseService _courseService;

    public DeleteCourseEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpDelete("{id:guid}")]
    [ValidateAntiForgeryToken]
    public override async Task<ActionResult> HandleAsync(DeleteCourseRequest request, CancellationToken cancellationToken = default)
    {
        var deleted = await _courseService.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
