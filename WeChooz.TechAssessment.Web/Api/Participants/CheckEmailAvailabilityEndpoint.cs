using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants/email-availability")]
[Tags("Participants")]
public class CheckEmailAvailabilityEndpoint : EndpointBaseAsync.WithRequest<CheckEmailAvailabilityRequest>.WithActionResult<EmailAvailabilityResponse>
{
    private readonly IParticipantService _participantService;

    public CheckEmailAvailabilityEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public override async Task<ActionResult<EmailAvailabilityResponse>> HandleAsync([FromQuery] CheckEmailAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { error = "Email is required" });

        var isAvailable = await _participantService.IsEmailAvailableAsync(request.Email, request.ExcludeId);
        var response = new EmailAvailabilityResponse
        {
            Email = request.Email,
            IsAvailable = isAvailable
        };
        
        return Ok(response);
    }
}
