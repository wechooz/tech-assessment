using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.UpdateParticipant;

public class UpdateParticipantCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateParticipantCommand, ParticipantDto?>
{
    public async Task<ParticipantDto?> Handle(UpdateParticipantCommand request, CancellationToken cancellationToken)
    {
        var existingParticipant = await unitOfWork.Participants.GetByIdAsync(request.Id);
        if (existingParticipant == null) return null;

        var originalId = existingParticipant.Id;

        existingParticipant.FirstName = request.Participant.FirstName;
        existingParticipant.LastName = request.Participant.LastName;
        existingParticipant.Email = request.Participant.Email;
        existingParticipant.CompanyName = request.Participant.CompanyName;
        existingParticipant.Id = originalId;

        var updatedParticipant = await unitOfWork.Participants.UpdateAsync(existingParticipant);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<ParticipantDto>(updatedParticipant);
    }
}