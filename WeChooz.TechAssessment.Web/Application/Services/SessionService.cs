using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IParticipantRepository _participantRepository;

    public SessionService(
        ISessionRepository sessionRepository,
        ICourseRepository courseRepository,
        IParticipantRepository participantRepository)
    {
        _sessionRepository = sessionRepository;
        _courseRepository = courseRepository;
        _participantRepository = participantRepository;
    }

    public async Task<IEnumerable<Session>> GetAllSessionsAsync()
    {
        return await _sessionRepository.GetAllAsync();
    }

    public async Task<Session?> GetSessionByIdAsync(int id)
    {
        return await _sessionRepository.GetByIdAsync(id);
    }

    public async Task<Session> CreateSessionAsync(Session session)
    {
        if (session == null)
            throw new ArgumentNullException(nameof(session));

        await ValidateSessionAsync(session);

        var sessionId = await _sessionRepository.AddAsync(session);
        return await _sessionRepository.GetByIdAsync(sessionId)
               ?? throw new InvalidOperationException("Failed to create session");
    }

    public async Task<bool> UpdateSessionAsync(Session session)
    {
        if (session == null)
            throw new ArgumentNullException(nameof(session));

        await ValidateSessionAsync(session);

        var existingSession = await _sessionRepository.GetByIdAsync(session.Id);
        if (existingSession == null)
            return false;

        return await _sessionRepository.UpdateAsync(session);
    }

    public async Task<bool> DeleteSessionAsync(int id)
    {
        return await _sessionRepository.DeleteAsync(id);
    }

    public async Task<bool> EnrollParticipantAsync(int sessionId, int participantId)
    {
        var session = await _sessionRepository.GetWithParticipantsAsync(sessionId);
        if (session == null)
            throw new ArgumentException("Session not found", nameof(sessionId));

        var participant = await _participantRepository.GetByIdAsync(participantId);
        if (participant == null)
            throw new ArgumentException("Participant not found", nameof(participantId));

        if (await IsSessionFullAsync(sessionId))
            throw new InvalidOperationException("Session is full");

        return await _sessionRepository.AddParticipantToSessionAsync(sessionId, participantId);
    }

    public async Task<bool> UnenrollParticipantAsync(int sessionId, int participantId)
    {
        return await _sessionRepository.RemoveParticipantFromSessionAsync(sessionId, participantId);
    }

    public async Task<bool> IsSessionFullAsync(int sessionId)
    {
        var session = await _sessionRepository.GetWithParticipantsAsync(sessionId);
        if (session?.Course == null)
            return true;

        var participantCount = await _sessionRepository.GetParticipantCountAsync(sessionId);
        return participantCount >= session.Course.MaxCapacity;
    }

    public async Task<int> GetAvailableSpotsAsync(int sessionId)
    {
        var session = await _sessionRepository.GetWithParticipantsAsync(sessionId);
        if (session?.Course == null)
            return 0;

        var participantCount = await _sessionRepository.GetParticipantCountAsync(sessionId);
        return Math.Max(0, session.Course.MaxCapacity - participantCount);
    }

    public async Task<IEnumerable<Session>> GetUpcomingSessionsAsync()
    {
        return await _sessionRepository.GetUpcomingSessionsAsync();
    }

    public async Task<IEnumerable<Session>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date cannot be later than end date");

        return await _sessionRepository.GetByDateRangeAsync(startDate, endDate);
    }

    private async Task ValidateSessionAsync(Session session)
    {
        if (session.StartDate <= DateTime.Now)
            throw new ArgumentException("Session start date must be in the future");

        var course = await _courseRepository.GetByIdAsync(session.CourseId);
        if (course == null)
            throw new ArgumentException("Invalid course specified");
    }
}
