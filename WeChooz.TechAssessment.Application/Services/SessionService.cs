using WeChooz.TechAssessment.Application.Exceptions;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SessionService(
        ISessionRepository sessionRepository,
        ICourseRepository courseRepository,
        IUnitOfWork unitOfWork)
    {
        _sessionRepository = sessionRepository;
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _sessionRepository.GetAllWithCourseAsync(cancellationToken);
    }

    public async Task<PagedResult<Session>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _sessionRepository.GetPagedWithCourseAsync(page, pageSize, cancellationToken);
    }

    public async Task<IReadOnlyList<Session>> GetFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        return await _sessionRepository.GetAllWithCourseFilteredAsync(targetAudience, deliveryMode, fromDate, toDate, cancellationToken);
    }

    public async Task<PagedResult<Session>> GetPagedFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _sessionRepository.GetPagedWithCourseFilteredAsync(targetAudience, deliveryMode, fromDate, toDate, page, pageSize, cancellationToken);
    }

    public async Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _sessionRepository.GetByIdWithCourseAsync(id, cancellationToken);
    }

    public async Task<Session> CreateAsync(CreateSessionInput input, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(input.CourseId, cancellationToken);
        if (course is null)
            throw new NotFoundException("Course not found.");

        var now = DateTime.UtcNow;
        var session = new Session
        {
            Id = Guid.NewGuid(),
            CourseId = input.CourseId,
            StartDate = input.StartDate,
            DeliveryMode = input.DeliveryMode,
            CreatedAt = now,
            UpdatedAt = now
        };
        await _sessionRepository.AddAsync(session, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return session;
    }

    public async Task<Session?> UpdateAsync(Guid id, UpdateSessionInput input, CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetByIdAsync(id, cancellationToken);
        if (session is null)
            return null;

        var course = await _courseRepository.GetByIdAsync(input.CourseId, cancellationToken);
        if (course is null)
            throw new NotFoundException("Course not found.");

        session.CourseId = input.CourseId;
        session.StartDate = input.StartDate;
        session.DeliveryMode = input.DeliveryMode;
        session.UpdatedAt = DateTime.UtcNow;
        await _sessionRepository.UpdateAsync(session, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return session;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetByIdAsync(id, cancellationToken);
        if (session is null)
            return false;
        await _sessionRepository.DeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
