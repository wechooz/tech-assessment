using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.ApiModels;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Api.Sessions;

[Route("api/sessions/{id:int}")]
[Tags("Sessions")]
public class GetSessionByIdEndpoint : EndpointBaseAsync.WithRequest<GetSessionByIdRequest>.WithActionResult<SessionResponseDto>
{
    private readonly ISessionService _sessionService;

    public GetSessionByIdEndpoint(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public override async Task<ActionResult<SessionResponseDto>> HandleAsync([FromRoute] GetSessionByIdRequest request, CancellationToken cancellationToken = default)
    {
        var session = await _sessionService.GetSessionByIdAsync(request.Id);
        return session is not null ? Ok(session.ToDto()) : NotFound();
    }
}
