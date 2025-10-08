using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{id:int}")]
[Tags("Sessions")]
public class UpdateSessionEndpoint : EndpointBaseAsync.WithRequest<UpdateSessionRequest>.WithActionResult
{
    private readonly ISessionService _sessionService;

    public UpdateSessionEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPut]
    public override async Task<ActionResult> HandleAsync([FromRoute] UpdateSessionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var session = new Session
            {
                Id = request.Id,
                CourseId = request.CourseId,
                StartDate = request.StartDate,
                Mode = request.Mode
            };

            var updated = await _sessionService.UpdateSessionAsync(session);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
