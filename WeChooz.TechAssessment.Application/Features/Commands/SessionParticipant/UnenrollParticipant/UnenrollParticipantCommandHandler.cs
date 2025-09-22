using MediatR;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UnenrollParticipant;

public class UnenrollParticipantCommandHandler(IUnitOfWork unitOfWork, ICacheInvalidationService cacheInvalidation)
    : IRequestHandler<UnenrollParticipantCommand, bool>
{
    public async Task<bool> Handle(UnenrollParticipantCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await unitOfWork.SessionParticipants
            .GetBySessionAndParticipantAsync(request.SessionId, request.ParticipantId);
        if (enrollment == null) return false;

        await unitOfWork.SessionParticipants.DeleteAsync(enrollment.Id);
        await unitOfWork.SaveChangesAsync();
        await cacheInvalidation.InvalidateSessionCacheAsync(cancellationToken);

        return true;
    }
}