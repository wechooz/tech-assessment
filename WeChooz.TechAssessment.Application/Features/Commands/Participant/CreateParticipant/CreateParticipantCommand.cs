using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.CreateParticipant;
public record CreateParticipantCommand(ParticipantDto Participant) : IRequest<ParticipantDto>;
