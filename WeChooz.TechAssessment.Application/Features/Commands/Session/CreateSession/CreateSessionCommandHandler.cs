using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Session.CreateSession;

public class CreateSessionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateSessionCommand, SessionDto>
{
    public async Task<SessionDto> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        var session = mapper.Map<Domain.Entities.Session>(request.Session);
        session.Id = Guid.NewGuid();
        session.DeliveryMode = MapDeliveryMode(request.Session.DeliveryMode);

        var createdSession = await unitOfWork.Sessions.AddAsync(session);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<SessionDto>(createdSession);
    }

    private static string MapDeliveryMode(string deliveryMode) =>
        deliveryMode.ToLowerInvariant() switch
        {
            "presentiel" or "présentiel" => "présentiel",
            "distance" or "à distance" => "à distance",
            _ => deliveryMode
        };
}