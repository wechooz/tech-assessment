using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants")]
[Tags("Participants")]
public class GetAllParticipantsEndpoint : EndpointBaseAsync.WithoutRequest.WithActionResult<IEnumerable<ParticipantResponseDto>>
{
    private readonly IParticipantService _participantService;

    public GetAllParticipantsEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<ParticipantResponseDto>>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var participants = await _participantService.GetAllParticipantsAsync();
        return Ok(participants.Select(p => p.ToDto()));
    }
}
