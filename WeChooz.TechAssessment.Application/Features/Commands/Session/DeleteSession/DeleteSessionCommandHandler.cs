using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Session.DeleteSession;

public class DeleteSessionCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteSessionCommand, bool>
{
    public async Task<bool> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await unitOfWork.Sessions.GetByIdAsync(request.Id);
        if (session == null) return false;

        await unitOfWork.Sessions.DeleteAsync(request.Id);
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}