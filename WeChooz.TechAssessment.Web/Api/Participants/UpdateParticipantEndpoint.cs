using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Api.Participants;

[Route("api/participants/{id:int}")]
[Tags("Participants")]
public class UpdateParticipantEndpoint : EndpointBaseAsync.WithRequest<UpdateParticipantRequest>.WithActionResult
{
    private readonly IParticipantService _participantService;

    public UpdateParticipantEndpoint(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpPut]
    public override async Task<ActionResult> HandleAsync([FromRoute] UpdateParticipantRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var participant = new Participant
            {
                Id = request.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                CompanyName = request.CompanyName
            };

            var updated = await _participantService.UpdateParticipantAsync(participant);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
