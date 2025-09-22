using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;
using Entities = WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.CreateParticipant;

public class CreateParticipantCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheInvalidationService cacheInvalidation)
    : IRequestHandler<CreateParticipantCommand, ParticipantDto>
{
    public async Task<ParticipantDto> Handle(CreateParticipantCommand request, CancellationToken cancellationToken)
    {
        if (request.Participant.SessionId.HasValue)
        {
            var session = await unitOfWork.Sessions.GetByIdAsync(request.Participant.SessionId.Value);
            if (session == null)
                throw new ArgumentException($"Session with ID {request.Participant.SessionId} does not exist.", nameof(request.Participant.SessionId));
        }

        var participant = new Entities.Participant
        {
            Id = Guid.NewGuid(),
            FirstName = request.Participant.FirstName,
            LastName = request.Participant.LastName,
            Email = request.Participant.Email,
            CompanyName = request.Participant.CompanyName
        };

        var createdParticipant = await unitOfWork.Participants.AddAsync(participant);

        if (request.Participant.SessionId.HasValue)
        {
            var sessionParticipant = new Entities.SessionParticipant
            {
                Id = Guid.NewGuid(),
                SessionId = request.Participant.SessionId.Value,
                ParticipantId = participant.Id,
                Status = "Enrolled"
            };
            await unitOfWork.SessionParticipants.AddAsync(sessionParticipant);
        }

        await unitOfWork.SaveChangesAsync();
        await cacheInvalidation.InvalidateParticipantCacheAsync(cancellationToken);

        var result = mapper.Map<ParticipantDto>(createdParticipant);
        result.SessionId = request.Participant.SessionId;
        return result;
    }
}