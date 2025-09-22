using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionById;

public class GetSessionByIdQueryHandler(ISessionRepository sessionRepository, IMapper mapper)
    : IRequestHandler<GetSessionByIdQuery, SessionDto?>
{
    public async Task<SessionDto?> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await sessionRepository.GetByIdAsync(request.Id);
        return session != null ? mapper.Map<SessionDto>(session) : null;
    }
}