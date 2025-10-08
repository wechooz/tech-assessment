using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants/{id:int}")]
[Tags("Participants")]
public class GetParticipantByIdEndpoint : EndpointBaseAsync.WithRequest<GetParticipantByIdRequest>.WithActionResult<ParticipantResponseDto>
{
    private readonly IParticipantService _participantService;

    public GetParticipantByIdEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public override async Task<ActionResult<ParticipantResponseDto>> HandleAsync([FromRoute] GetParticipantByIdRequest request, CancellationToken cancellationToken = default)
    {
        var participant = await _participantService.GetParticipantByIdAsync(request.Id);
        return participant is not null ? Ok(participant.ToDto()) : NotFound();
    }
}
