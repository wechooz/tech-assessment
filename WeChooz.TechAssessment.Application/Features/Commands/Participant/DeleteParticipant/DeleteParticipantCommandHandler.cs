using MediatR;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.DeleteParticipant;

public class DeleteParticipantCommandHandler(IUnitOfWork unitOfWork, ICacheInvalidationService cacheInvalidation)
    : IRequestHandler<DeleteParticipantCommand, bool>
{
    public async Task<bool> Handle(DeleteParticipantCommand request, CancellationToken cancellationToken)
    {
        var participant = await unitOfWork.Participants.GetByIdAsync(request.Id);
        if (participant == null) return false;

        await unitOfWork.Participants.DeleteAsync(request.Id);
        await unitOfWork.SaveChangesAsync();
        await cacheInvalidation.InvalidateParticipantCacheAsync(cancellationToken);

        return true;
    }
}