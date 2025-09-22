using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Session.UpdateSession;
public record UpdateSessionCommand(Guid Id, SessionDto Session) : IRequest<SessionDto?>;
