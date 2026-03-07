using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Infrastructure.Persistence;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly FormationDbContext _context;

    public SessionRepository(FormationDbContext context)
    {
        _context = context;
    }

    public async Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Sessions.FindAsync([id], cancellationToken);

    public async Task<Session?> GetByIdWithCourseAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Sessions
            .AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Session>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Sessions.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Session>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken = default) =>
        await _context.Sessions.Where(s => s.CourseId == courseId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Session>> GetAllWithCourseAsync(CancellationToken cancellationToken = default) =>
        await _context.Sessions
            .AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Session>> GetPagedWithCourseAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Sessions
            .AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .OrderBy(s => s.StartDate);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Session>(items, total, page, pageSize);
    }

    public async Task<IReadOnlyList<Session>> GetAllWithCourseFilteredAsync(TargetAudience? targetAudience, DeliveryMode? deliveryMode, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var query = _context.Sessions
            .AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .AsQueryable();
        if (targetAudience.HasValue)
            query = query.Where(s => s.Course != null && s.Course.TargetAudience == targetAudience.Value);
        if (deliveryMode.HasValue)
            query = query.Where(s => s.DeliveryMode == deliveryMode.Value);
        if (fromDate.HasValue)
            query = query.Where(s => s.StartDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(s => s.StartDate <= toDate.Value);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Session>> GetPagedWithCourseFilteredAsync(
        TargetAudience? targetAudience, DeliveryMode? deliveryMode,
        DateTime? fromDate, DateTime? toDate,
        int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Sessions
            .AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.Participants)
            .AsQueryable();
        if (targetAudience.HasValue)
            query = query.Where(s => s.Course != null && s.Course.TargetAudience == targetAudience.Value);
        if (deliveryMode.HasValue)
            query = query.Where(s => s.DeliveryMode == deliveryMode.Value);
        if (fromDate.HasValue)
            query = query.Where(s => s.StartDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(s => s.StartDate <= toDate.Value);
        var ordered = query.OrderBy(s => s.StartDate);
        var total = await ordered.CountAsync(cancellationToken);
        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Session>(items, total, page, pageSize);
    }

    public async Task<Session> AddAsync(Session session, CancellationToken cancellationToken = default)
    {
        await _context.Sessions.AddAsync(session, cancellationToken);
        return session;
    }

    public Task UpdateAsync(Session session, CancellationToken cancellationToken = default)
    {
        _context.Sessions.Update(session);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var session = await _context.Sessions.FindAsync([id], cancellationToken);
        if (session is not null)
            _context.Sessions.Remove(session);
    }
}
