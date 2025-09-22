using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UpdateEnrollmentStatus;
public record UpdateEnrollmentStatusCommand(Guid SessionId, Guid ParticipantId, string Status) : IRequest<bool>;
