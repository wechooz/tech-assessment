using WeChooz.TechAssessment.Application.Exceptions;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Services;

public class ParticipantService : IParticipantService
{
    private readonly IParticipantRepository _participantRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ParticipantService(
        IParticipantRepository participantRepository,
        ISessionRepository sessionRepository,
        IUnitOfWork unitOfWork)
    {
        _participantRepository = participantRepository;
        _sessionRepository = sessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Participant>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await _participantRepository.GetBySessionIdAsync(sessionId, cancellationToken);
    }

    public async Task<Participant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _participantRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Participant> CreateAsync(Guid sessionId, CreateParticipantInput input, CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetByIdWithCourseAsync(sessionId, cancellationToken);
        if (session is null)
            throw new NotFoundException("Session not found.");

        var count = await _participantRepository.CountBySessionIdAsync(sessionId, cancellationToken);
        var maxCapacity = session.Course?.MaxCapacity ?? 0;
        if (count >= maxCapacity)
            throw new ConflictException("Session is full.");

        var participant = new Participant
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            LastName = input.LastName,
            FirstName = input.FirstName,
            Email = input.Email,
            CompanyName = input.CompanyName,
            CreatedAt = DateTime.UtcNow
        };
        await _participantRepository.AddAsync(participant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return participant;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var participant = await _participantRepository.GetByIdAsync(id, cancellationToken);
        if (participant is null)
            return false;
        await _participantRepository.DeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
