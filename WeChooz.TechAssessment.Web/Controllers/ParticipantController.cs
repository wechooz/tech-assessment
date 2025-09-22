using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Features.Commands.Participant.CreateParticipant;
using WeChooz.TechAssessment.Application.Features.Commands.Participant.DeleteParticipant;
using WeChooz.TechAssessment.Application.Features.Commands.Participant.UpdateParticipant;
using WeChooz.TechAssessment.Application.Features.Queries.Participant.GetAllParticipants;
using WeChooz.TechAssessment.Application.Features.Queries.Participant.CheckParticipantSessions;

namespace WeChooz.TechAssessment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParticipantController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ParticipantDto>>> GetAllParticipants()
    {
        var result = await mediator.Send(new GetAllParticipantsQuery());
        return Ok(result);
    }

    [HttpGet("paginated")]
    [Authorize]
    public async Task<ActionResult<PaginatedResult<ParticipantDto>>> GetPaginatedParticipants(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDirection = "asc",
        [FromQuery] string? companyFilter = null)
    {
        var result = await mediator.Send(new GetPaginatedParticipantsQuery(page, pageSize, search, sortBy, sortDirection, companyFilter));
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ParticipantDto>> CreateParticipant([FromBody] ParticipantDto participantDto)
    {
        var result = await mediator.Send(new CreateParticipantCommand(participantDto));
        return CreatedAtAction(nameof(GetAllParticipants), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<ParticipantDto>> UpdateParticipant(Guid id, [FromBody] ParticipantDto participantDto)
    {
        if (id != participantDto.Id)
            return BadRequest("ID mismatch");

        var result = await mediator.Send(new UpdateParticipantCommand(id, participantDto));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("{id}/has-sessions")]
    [Authorize]
    public async Task<ActionResult<bool>> CheckParticipantSessions(Guid id)
    {
        var result = await mediator.Send(new CheckParticipantSessionsQuery(id));
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<ActionResult> DeleteParticipant(Guid id)
    {
        var result = await mediator.Send(new DeleteParticipantCommand(id));
        return result ? NoContent() : NotFound();
    }
}