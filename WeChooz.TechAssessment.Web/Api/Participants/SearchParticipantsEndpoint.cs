using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants/search")]
[Tags("Participants")]
public class SearchParticipantsEndpoint : EndpointBaseAsync.WithRequest<SearchParticipantsRequest>.WithActionResult<IEnumerable<ParticipantResponseDto>>
{
    private readonly IParticipantService _participantService;

    public SearchParticipantsEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public override async Task<ActionResult<IEnumerable<ParticipantResponseDto>>> HandleAsync([FromQuery] SearchParticipantsRequest request, CancellationToken cancellationToken = default)
    {
        var participants = await _participantService.SearchParticipantsAsync(request.Q ?? "");
        return Ok(participants.Select(p => p.ToDto()));
    }
}
