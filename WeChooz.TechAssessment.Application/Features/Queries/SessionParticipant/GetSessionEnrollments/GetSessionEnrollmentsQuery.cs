using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.SessionParticipant.GetSessionEnrollments;
public record GetSessionEnrollmentsQuery(Guid SessionId) : IRequest<IEnumerable<SessionParticipantDto>>;
