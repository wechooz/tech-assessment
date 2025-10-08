using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{id:int}/availability")]
[Tags("Sessions")]
public class GetSessionAvailabilityEndpoint : EndpointBaseAsync.WithRequest<GetSessionAvailabilityRequest>.WithActionResult<SessionAvailabilityResponse>
{
    private readonly ISessionService _sessionService;

    public GetSessionAvailabilityEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<SessionAvailabilityResponse>> HandleAsync([FromRoute] GetSessionAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        var isFull = await _sessionService.IsSessionFullAsync(request.Id);
        var availableSpots = await _sessionService.GetAvailableSpotsAsync(request.Id);
        
        var response = new SessionAvailabilityResponse
        {
            SessionId = request.Id,
            IsFull = isFull,
            AvailableSpots = availableSpots
        };
        
        return Ok(response);
    }
}
