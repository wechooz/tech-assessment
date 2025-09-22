using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Session.UpdateSession;

public class UpdateSessionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateSessionCommand, SessionDto?>
{
    public async Task<SessionDto?> Handle(UpdateSessionCommand request, CancellationToken cancellationToken)
    {
        var existingSession = await unitOfWork.Sessions.GetByIdAsync(request.Id);
        if (existingSession == null) return null;

        mapper.Map(request.Session, existingSession);
        existingSession.Id = request.Id;
        existingSession.DeliveryMode = MapDeliveryMode(request.Session.DeliveryMode);

        var updatedSession = await unitOfWork.Sessions.UpdateAsync(existingSession);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<SessionDto>(updatedSession);
    }

    private static string MapDeliveryMode(string deliveryMode) =>
        deliveryMode.ToLowerInvariant() switch
        {
            "presentiel" or "présentiel" => "présentiel",
            "distance" or "à distance" => "à distance",
            _ => deliveryMode
        };
}