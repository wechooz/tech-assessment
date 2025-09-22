using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.DeleteParticipant;
public record DeleteParticipantCommand(Guid Id) : IRequest<bool>;
