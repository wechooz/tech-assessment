using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants")]
[Tags("Participants")]
public class CreateParticipantEndpoint : EndpointBaseAsync.WithRequest<CreateParticipantRequest>.WithActionResult<ParticipantResponseDto>
{
    private readonly IParticipantService _participantService;

    public CreateParticipantEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpPost]
    public override async Task<ActionResult<ParticipantResponseDto>> HandleAsync([FromBody] CreateParticipantRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var participant = new Participant
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                CompanyName = request.CompanyName
            };

            var createdParticipant = await _participantService.CreateParticipantAsync(participant);
            return CreatedAtAction(nameof(GetParticipantByIdEndpoint), new { id = createdParticipant.Id }, createdParticipant.ToDto());
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
