using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;
using Entities = WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.BulkEnrollParticipants;

public class BulkEnrollParticipantsCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<BulkEnrollParticipantsCommand, BulkEnrollResult>
{
    public async Task<BulkEnrollResult> Handle(BulkEnrollParticipantsCommand request, CancellationToken cancellationToken)
    {
        var result = new BulkEnrollResult();

        var session = await unitOfWork.Sessions.GetByIdAsync(request.SessionId);
        if (session == null)
        {
            result.Errors.Add($"Session with ID {request.SessionId} does not exist");
            result.FailureCount = request.ParticipantIds.Count();
            result.FailedParticipantIds.AddRange(request.ParticipantIds);
            return result;
        }

        foreach (var participantId in request.ParticipantIds)
        {
            try
            {
                var participant = await unitOfWork.Participants.GetByIdAsync(participantId);
                if (participant == null)
                {
                    result.Errors.Add($"Participant with ID {participantId} does not exist");
                    result.FailedParticipantIds.Add(participantId);
                    result.FailureCount++;
                    continue;
                }

                var existingEnrollment = await unitOfWork.SessionParticipants
                    .GetBySessionAndParticipantAsync(request.SessionId, participantId);
                if (existingEnrollment != null)
                {
                    result.Errors.Add($"Participant {participantId} is already enrolled in session {request.SessionId}");
                    result.FailedParticipantIds.Add(participantId);
                    result.FailureCount++;
                    continue;
                }

                var sessionParticipant = new Entities.SessionParticipant
                {
                    Id = Guid.NewGuid(),
                    SessionId = request.SessionId,
                    ParticipantId = participantId,
                    Status = "Enrolled"
                };

                await unitOfWork.SessionParticipants.AddAsync(sessionParticipant);
                result.EnrolledParticipantIds.Add(participantId);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error enrolling participant {participantId}: {ex.Message}");
                result.FailedParticipantIds.Add(participantId);
                result.FailureCount++;
            }
        }

        if (result.SuccessCount > 0)
            await unitOfWork.SaveChangesAsync();

        return result;
    }
}