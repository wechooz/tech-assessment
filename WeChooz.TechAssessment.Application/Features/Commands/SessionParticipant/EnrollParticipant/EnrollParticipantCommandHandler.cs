using MediatR;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;
using Entities = WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.EnrollParticipant;

public class EnrollParticipantCommandHandler(IUnitOfWork unitOfWork, ICacheInvalidationService cacheInvalidation)
    : IRequestHandler<EnrollParticipantCommand, bool>
{
    public async Task<bool> Handle(EnrollParticipantCommand request, CancellationToken cancellationToken)
    {
        var session = await unitOfWork.Sessions.GetByIdAsync(request.SessionId);
        if (session == null) return false;

        var participant = await unitOfWork.Participants.GetByIdAsync(request.ParticipantId);
        if (participant == null) return false;

        var existingEnrollment = await unitOfWork.SessionParticipants
            .GetBySessionAndParticipantAsync(request.SessionId, request.ParticipantId);
        if (existingEnrollment != null) return false;

        var sessionParticipant = new Entities.SessionParticipant
        {
            Id = Guid.NewGuid(),
            SessionId = request.SessionId,
            ParticipantId = request.ParticipantId,
            Status = "Enrolled"
        };

        await unitOfWork.SessionParticipants.AddAsync(sessionParticipant);
        await unitOfWork.SaveChangesAsync();
        await cacheInvalidation.InvalidateSessionCacheAsync(cancellationToken);

        return true;
    }
}