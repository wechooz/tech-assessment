using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Endpoints;

[Route("_api/public/sessions")]
public class GetPublicSessionByIdEndpoint : EndpointBaseAsync
    .WithRequest<GetPublicSessionByIdRequest>
    .WithActionResult<PublicSessionDetailDto>
{
    private readonly ISessionService _sessionService;

    public GetPublicSessionByIdEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet("{id:guid}")]
    public override async Task<ActionResult<PublicSessionDetailDto>> HandleAsync(GetPublicSessionByIdRequest request, CancellationToken cancellationToken = default)
    {
        var session = await _sessionService.GetByIdAsync(request.Id, cancellationToken);
        if (session is null)
            return NotFound();
        var course = session.Course;
        var maxCapacity = course?.MaxCapacity ?? 0;
        var participantCount = session.Participants?.Count ?? 0;
        var dto = new PublicSessionDetailDto(
            session.Id,
            session.CourseId,
            course?.Name ?? string.Empty,
            course?.ShortDescription ?? string.Empty,
            course?.LongDescription ?? string.Empty,
            course?.TargetAudience ?? Domain.Enums.TargetAudience.Elu,
            session.StartDate,
            course?.DurationInDays ?? 0,
            session.DeliveryMode,
            maxCapacity,
            maxCapacity - participantCount,
            course?.TrainerFirstName ?? string.Empty,
            course?.TrainerLastName ?? string.Empty,
            session.CreatedAt,
            session.UpdatedAt);
        return Ok(dto);
    }
}
