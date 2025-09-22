using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.CheckParticipantSessions;
public record CheckParticipantSessionsQuery(Guid ParticipantId) : IRequest<bool>;
