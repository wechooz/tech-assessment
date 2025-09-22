using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.UpdateParticipant;
public record UpdateParticipantCommand(Guid Id, ParticipantDto Participant) : IRequest<ParticipantDto?>;
