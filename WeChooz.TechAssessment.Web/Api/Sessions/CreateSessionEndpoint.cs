using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions")]
[Tags("Sessions")]
public class CreateSessionEndpoint : EndpointBaseAsync.WithRequest<CreateSessionRequest>.WithActionResult<SessionResponseDto>
{
    private readonly ISessionService _sessionService;

    public CreateSessionEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost]
    public override async Task<ActionResult<SessionResponseDto>> HandleAsync([FromBody] CreateSessionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var session = new Session
            {
                CourseId = request.CourseId,
                StartDate = request.StartDate,
                Mode = request.Mode
            };

            var createdSession = await _sessionService.CreateSessionAsync(session);
            return CreatedAtAction(nameof(GetSessionByIdEndpoint), new { id = createdSession.Id }, createdSession.ToDto());
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
