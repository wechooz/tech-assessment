using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetParticipantCount;
public record GetParticipantCountQuery(Guid SessionId) : IRequest<int>;
