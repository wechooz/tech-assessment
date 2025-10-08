using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{sessionId:int}/enroll/{participantId:int}")]
[Tags("Sessions")]
public class UnenrollParticipantEndpoint : EndpointBaseAsync.WithRequest<UnenrollParticipantRequest>.WithActionResult<EnrollmentResponse>
{
    private readonly ISessionService _sessionService;

    public UnenrollParticipantEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpDelete]
    public override async Task<ActionResult<EnrollmentResponse>> HandleAsync([FromRoute] UnenrollParticipantRequest request, CancellationToken cancellationToken = default)
    {
        var unenrolled = await _sessionService.UnenrollParticipantAsync(request.SessionId, request.ParticipantId);
        return unenrolled 
            ? Ok(new EnrollmentResponse { Message = "Participant unenrolled successfully" })
            : BadRequest(new EnrollmentResponse { Message = "Failed to unenroll participant" });
    }
}
