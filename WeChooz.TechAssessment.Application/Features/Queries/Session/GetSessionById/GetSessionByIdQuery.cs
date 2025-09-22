using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionById;
public record GetSessionByIdQuery(Guid Id) : IRequest<SessionDto?>;
