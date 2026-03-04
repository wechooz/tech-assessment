using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Dtos;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Endpoints;

[Route("_api/public/sessions")]
public class ListPublicSessionsEndpoint : EndpointBaseAsync
    .WithRequest<ListPublicSessionsRequest>
    .WithActionResult<IEnumerable<PublicSessionListItemDto>>
{
    private readonly ISessionService _sessionService;
    private readonly IParticipantRepository _participantRepository;

    public ListPublicSessionsEndpoint(ISessionService sessionService, IParticipantRepository participantRepository)
    {
        _sessionService = sessionService;
        _participantRepository = participantRepository;
    }

    [HttpGet]
    [OutputCache(PolicyName = "PublicSessions")]
    public override async Task<ActionResult<IEnumerable<PublicSessionListItemDto>>> HandleAsync([FromQuery] ListPublicSessionsRequest request, CancellationToken cancellationToken = default)
    {
        var sessions = await _sessionService.GetFilteredAsync(
            request.Audience,
            request.DeliveryMode,
            request.FromDate,
            request.ToDate,
            cancellationToken);
        var dtos = new List<PublicSessionListItemDto>();
        foreach (var s in sessions)
        {
            var count = await _participantRepository.CountBySessionIdAsync(s.Id, cancellationToken);
            var course = s.Course;
            var maxCapacity = course?.MaxCapacity ?? 0;
            dtos.Add(new PublicSessionListItemDto(
                s.Id,
                s.CourseId,
                course?.Name ?? string.Empty,
                course?.ShortDescription ?? string.Empty,
                course?.TargetAudience ?? Domain.Enums.TargetAudience.Elu,
                s.StartDate,
                course?.DurationInDays ?? 0,
                s.DeliveryMode,
                maxCapacity,
                maxCapacity - count,
                course?.TrainerFirstName ?? string.Empty,
                course?.TrainerLastName ?? string.Empty));
        }
        return Ok(dtos);
    }
}
