using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{sessionId:int}/enroll")]
[Tags("Sessions")]
public class EnrollParticipantEndpoint : EndpointBaseAsync.WithRequest<EnrollParticipantRequest>.WithActionResult<EnrollmentResponse>
{
    private readonly ISessionService _sessionService;

    public EnrollParticipantEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost]
    public override async Task<ActionResult<EnrollmentResponse>> HandleAsync([FromRoute] EnrollParticipantRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var enrolled = await _sessionService.EnrollParticipantAsync(request.SessionId, request.ParticipantId);
            return enrolled 
                ? Ok(new EnrollmentResponse { Message = "Participant enrolled successfully" })
                : BadRequest(new EnrollmentResponse { Message = "Failed to enroll participant" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new EnrollmentResponse { Message = ex.Message });
        }
    }
}
