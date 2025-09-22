using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.EnrollParticipant;
public record EnrollParticipantCommand(Guid SessionId, Guid ParticipantId) : IRequest<bool>;
