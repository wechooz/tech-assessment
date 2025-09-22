using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.Session.DeleteSession;
public record DeleteSessionCommand(Guid Id) : IRequest<bool>;
