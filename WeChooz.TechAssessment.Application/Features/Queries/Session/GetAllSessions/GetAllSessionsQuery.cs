using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetAllSessions;
public record GetAllSessionsQuery : IRequest<IEnumerable<SessionDto>>;
