using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.CheckParticipantSessions;
public class CheckParticipantSessionsQueryHandler : IRequestHandler<CheckParticipantSessionsQuery, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    public CheckParticipantSessionsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<bool> Handle(CheckParticipantSessionsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.SessionParticipants.HasActiveSessionsAsync(request.ParticipantId);
    }
}
