using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetMaximumPlaces;
public class GetMaximumPlacesQueryHandler : IRequestHandler<GetMaximumPlacesQuery, int>
{
    private readonly ISessionRepository _sessionRepository;
    public GetMaximumPlacesQueryHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }
    public async Task<int> Handle(GetMaximumPlacesQuery request, CancellationToken cancellationToken)
    {
        return await _sessionRepository.GetMaximumPlacesAsync(request.SessionId);
    }
}
