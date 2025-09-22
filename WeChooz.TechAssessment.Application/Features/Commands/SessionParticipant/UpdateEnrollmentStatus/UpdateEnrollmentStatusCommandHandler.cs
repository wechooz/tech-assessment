using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UpdateEnrollmentStatus;

public class UpdateEnrollmentStatusCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEnrollmentStatusCommand, bool>
{
    private static readonly string[] ValidStatuses = ["Enrolled", "Confirmed", "Cancelled", "Completed"];

    public async Task<bool> Handle(UpdateEnrollmentStatusCommand request, CancellationToken cancellationToken)
    {
        if (!ValidStatuses.Contains(request.Status))
            throw new ArgumentException($"Invalid status. Valid statuses: {string.Join(", ", ValidStatuses)}");

        var enrollment = await unitOfWork.SessionParticipants
            .GetBySessionAndParticipantAsync(request.SessionId, request.ParticipantId);
        if (enrollment == null) return false;

        enrollment.Status = request.Status;
        await unitOfWork.SessionParticipants.UpdateAsync(enrollment);
        await unitOfWork.SaveChangesAsync();

        return true;
    }
}