using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetParticipantCount;
public class GetParticipantCountQueryHandler : IRequestHandler<GetParticipantCountQuery, int>
{
    private readonly ISessionRepository _sessionRepository;
    public GetParticipantCountQueryHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }
    public async Task<int> Handle(GetParticipantCountQuery request, CancellationToken cancellationToken)
    {
        return await _sessionRepository.GetParticipantCountAsync(request.SessionId);
    }
}
