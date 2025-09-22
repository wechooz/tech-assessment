using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.UnenrollParticipant;
public record UnenrollParticipantCommand(Guid SessionId, Guid ParticipantId) : IRequest<bool>;
