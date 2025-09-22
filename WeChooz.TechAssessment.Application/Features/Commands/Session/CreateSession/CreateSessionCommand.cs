using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Session.CreateSession;
public record CreateSessionCommand(SessionDto Session) : IRequest<SessionDto>;
