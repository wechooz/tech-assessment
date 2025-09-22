using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.GetParticipantsBySession;
public record GetParticipantsBySessionQuery(Guid SessionId) : IRequest<IEnumerable<ParticipantDto>>;
