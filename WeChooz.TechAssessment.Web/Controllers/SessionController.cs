using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Features.Commands.Session.CreateSession;
using WeChooz.TechAssessment.Application.Features.Commands.Session.DeleteSession;
using WeChooz.TechAssessment.Application.Features.Commands.Session.UpdateSession;
using WeChooz.TechAssessment.Application.Features.Queries.Session.GetAllSessions;
using WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionById;
using WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionsByCourse;
using WeChooz.TechAssessment.Application.Features.Queries.Participant.GetParticipantsBySession;
using WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.EnrollParticipant;
using WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UnenrollParticipant;
using WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UpdateEnrollmentStatus;
using WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.BulkEnrollParticipants;
using WeChooz.TechAssessment.Application.Features.Queries.SessionParticipant.GetSessionEnrollments;
using WeChooz.TechAssessment.Application.Features.Queries.Session.GetMaximumPlaces;
using WeChooz.TechAssessment.Application.Features.Queries.Session.GetParticipantCount;
using WeChooz.TechAssessment.Application.Features.Queries.Session.SearchSessions;

namespace WeChooz.TechAssessment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetAllSessions()
    {
        var result = await mediator.Send(new GetAllSessionsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SessionDto>> GetSessionById(Guid id)
    {
        var result = await mediator.Send(new GetSessionByIdQuery(id));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("course/{courseId}")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessionsByCourse(Guid courseId)
    {
        var result = await mediator.Send(new GetSessionsByCourseQuery(courseId));
        return Ok(result);
    }
    [HttpPost]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult<SessionDto>> CreateSession([FromBody] SessionDto sessionDto)
    {
        var result = await mediator.Send(new CreateSessionCommand(sessionDto));
        return CreatedAtAction(nameof(GetSessionById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult<SessionDto>> UpdateSession(Guid id, [FromBody] SessionDto sessionDto)
    {
        if (id != sessionDto.Id)
            return BadRequest("ID mismatch");

        var result = await mediator.Send(new UpdateSessionCommand(id, sessionDto));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult> DeleteSession(Guid id)
    {
        var result = await mediator.Send(new DeleteSessionCommand(id));
        return result ? NoContent() : NotFound();
    }

    [HttpGet("{sessionId}/participants")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ParticipantDto>>> GetSessionParticipants(Guid sessionId)
    {
        var result = await mediator.Send(new GetParticipantsBySessionQuery(sessionId));
        return Ok(result);
    }

    [HttpGet("{sessionId}/enrollments")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<SessionParticipantDto>>> GetSessionEnrollments(Guid sessionId)
    {
        var result = await mediator.Send(new GetSessionEnrollmentsQuery(sessionId));
        return Ok(result);
    }

    [HttpPost("{sessionId}/participants/{participantId}/enroll")]
    [Authorize]
    public async Task<ActionResult> EnrollParticipant(Guid sessionId, Guid participantId)
    {
        var result = await mediator.Send(new EnrollParticipantCommand(sessionId, participantId));
        return result
            ? Ok(new { message = "Participant inscrit avec succès" })
            : BadRequest("Unable to enroll participant. Check if session/participant exists or if already enrolled.");
    }

    [HttpPost("{sessionId}/participants/{participantId}/unenroll")]
    [Authorize]
    public async Task<ActionResult> UnenrollParticipant(Guid sessionId, Guid participantId)
    {
        var result = await mediator.Send(new UnenrollParticipantCommand(sessionId, participantId));
        return result
            ? Ok(new { message = "Participant désinscrit avec succès" })
            : NotFound("Inscription non trouvée");
    }

    [HttpPut("{sessionId}/participants/{participantId}/status")]
    [Authorize]
    public async Task<ActionResult> UpdateEnrollmentStatus(Guid sessionId, Guid participantId, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var result = await mediator.Send(new UpdateEnrollmentStatusCommand(sessionId, participantId, request.Status));
            return result
                ? Ok(new { message = "Statut d'inscription mis à jour avec succès" })
                : NotFound("Inscription non trouvée");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{sessionId}/participants/bulk-enroll")]
    [Authorize]
    public async Task<ActionResult<BulkEnrollResult>> BulkEnrollParticipants(Guid sessionId, [FromBody] BulkEnrollRequest request)
    {
        var result = await mediator.Send(new BulkEnrollParticipantsCommand(sessionId, request.ParticipantIds));
        return result.SuccessCount == 0 ? BadRequest(result) : Ok(result);
    }

    [HttpGet("{sessionId}/maximum-places")]
    public async Task<ActionResult<int>> GetMaximumPlaces(Guid sessionId)
    {
        var result = await mediator.Send(new GetMaximumPlacesQuery(sessionId));
        return Ok(result);
    }

    [HttpGet("{sessionId}/participant-count")]
    public async Task<ActionResult<int>> GetParticipantCount(Guid sessionId)
    {
        var result = await mediator.Send(new GetParticipantCountQuery(sessionId));
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<SessionSearchResult>> SearchSessions(
        [FromQuery] string? searchQuery,
        [FromQuery] string? targetAudience,
        [FromQuery] string? deliveryMode,
        [FromQuery] string? dateFilter,
        [FromQuery] DateTime? dateValue,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await mediator.Send(new SearchSessionsQuery(
            searchQuery,
            targetAudience,
            deliveryMode,
            dateFilter,
            dateValue,
            startDate,
            endDate,
            page,
            pageSize));
        return Ok(result);
    }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
public class BulkEnrollRequest
{
    public List<Guid> ParticipantIds { get; set; } = new();
}