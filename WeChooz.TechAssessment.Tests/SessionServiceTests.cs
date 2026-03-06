using WeChooz.TechAssessment.Application.Exceptions;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Tests;

public class SessionServiceTests
{
    private readonly Mock<ISessionRepository> _sessionRepo = new();
    private readonly Mock<ICourseRepository> _courseRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly SessionService _sut;

    public SessionServiceTests()
    {
        _sut = new SessionService(_sessionRepo.Object, _courseRepo.Object, _unitOfWork.Object);
    }

    private static Course ValidCourse(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Name = "Droit syndical",
        MaxCapacity = 10
    };

    private static CreateSessionInput ValidCreateInput(Guid? courseId = null) => new(
        CourseId: courseId ?? Guid.NewGuid(),
        StartDate: DateTime.UtcNow.AddDays(30),
        DeliveryMode: DeliveryMode.InPerson);

    private static UpdateSessionInput ValidUpdateInput(Guid? courseId = null) => new(
        CourseId: courseId ?? Guid.NewGuid(),
        StartDate: DateTime.UtcNow.AddDays(60),
        DeliveryMode: DeliveryMode.Remote);

    // ── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsSessions()
    {
        var sessions = new List<Session> { new() { Id = Guid.NewGuid() } };
        _sessionRepo.Setup(r => r.GetAllWithCourseAsync(default)).ReturnsAsync(sessions);

        var result = await _sut.GetAllAsync();

        Assert.Single(result);
    }

    // ── GetPagedAsync ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_ReturnsPagedResult()
    {
        var sessions = new List<Session> { new() { Id = Guid.NewGuid() }, new() { Id = Guid.NewGuid() } };
        var paged = new PagedResult<Session>(sessions, 25, 2, 10);
        _sessionRepo.Setup(r => r.GetPagedWithCourseAsync(2, 10, default)).ReturnsAsync(paged);

        var result = await _sut.GetPagedAsync(2, 10);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(25, result.Total);
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
    }

    // ── GetFilteredAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetFilteredAsync_PassesFiltersToRepository()
    {
        var audience = TargetAudience.Elu;
        var mode = DeliveryMode.Remote;
        var from = DateTime.UtcNow;
        var to = DateTime.UtcNow.AddMonths(1);
        _sessionRepo.Setup(r => r.GetAllWithCourseFilteredAsync(audience, mode, from, to, default))
            .ReturnsAsync(new List<Session>());

        await _sut.GetFilteredAsync(audience, mode, from, to);

        _sessionRepo.Verify(r => r.GetAllWithCourseFilteredAsync(audience, mode, from, to, default), Times.Once);
    }

    [Fact]
    public async Task GetFilteredAsync_WithNoFilters_PassesNullsToRepository()
    {
        _sessionRepo.Setup(r => r.GetAllWithCourseFilteredAsync(null, null, null, null, default))
            .ReturnsAsync(new List<Session>());

        await _sut.GetFilteredAsync(null, null, null, null);

        _sessionRepo.Verify(r => r.GetAllWithCourseFilteredAsync(null, null, null, null, default), Times.Once);
    }

    // ── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ReturnsSession_WhenExists()
    {
        var id = Guid.NewGuid();
        var session = new Session { Id = id };
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(id, default)).ReturnsAsync(session);

        var result = await _sut.GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Session?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    // ── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ReturnsSession_WhenCourseExists()
    {
        var course = ValidCourse();
        var input = ValidCreateInput(course.Id);
        _courseRepo.Setup(r => r.GetByIdAsync(course.Id, default)).ReturnsAsync(course);
        _sessionRepo.Setup(r => r.AddAsync(It.IsAny<Session>(), default)).ReturnsAsync((Session s, CancellationToken _) => s);

        var result = await _sut.CreateAsync(input);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(input.CourseId, result.CourseId);
        Assert.Equal(input.StartDate, result.StartDate);
        Assert.Equal(input.DeliveryMode, result.DeliveryMode);
    }

    [Fact]
    public async Task CreateAsync_SetsTimestamps()
    {
        var course = ValidCourse();
        var before = DateTime.UtcNow.AddSeconds(-1);
        _courseRepo.Setup(r => r.GetByIdAsync(course.Id, default)).ReturnsAsync(course);
        _sessionRepo.Setup(r => r.AddAsync(It.IsAny<Session>(), default)).ReturnsAsync((Session s, CancellationToken _) => s);

        var result = await _sut.CreateAsync(ValidCreateInput(course.Id));

        Assert.True(result.CreatedAt >= before);
        Assert.Equal(result.CreatedAt, result.UpdatedAt);
    }

    [Fact]
    public async Task CreateAsync_ThrowsNotFoundException_WhenCourseNotFound()
    {
        _courseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Course?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(ValidCreateInput()));

        _sessionRepo.Verify(r => r.AddAsync(It.IsAny<Session>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsAddAndSaveChanges()
    {
        var course = ValidCourse();
        _courseRepo.Setup(r => r.GetByIdAsync(course.Id, default)).ReturnsAsync(course);
        _sessionRepo.Setup(r => r.AddAsync(It.IsAny<Session>(), default)).ReturnsAsync((Session s, CancellationToken _) => s);

        await _sut.CreateAsync(ValidCreateInput(course.Id));

        _sessionRepo.Verify(r => r.AddAsync(It.IsAny<Session>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    // ── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedSession_WhenExists()
    {
        var sessionId = Guid.NewGuid();
        var course = ValidCourse();
        var existing = new Session { Id = sessionId, CourseId = Guid.NewGuid(), DeliveryMode = DeliveryMode.InPerson };
        var input = ValidUpdateInput(course.Id);
        _sessionRepo.Setup(r => r.GetByIdAsync(sessionId, default)).ReturnsAsync(existing);
        _courseRepo.Setup(r => r.GetByIdAsync(course.Id, default)).ReturnsAsync(course);

        var result = await _sut.UpdateAsync(sessionId, input);

        Assert.NotNull(result);
        Assert.Equal(input.CourseId, result.CourseId);
        Assert.Equal(input.StartDate, result.StartDate);
        Assert.Equal(input.DeliveryMode, result.DeliveryMode);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenSessionNotFound()
    {
        _sessionRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Session?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), ValidUpdateInput());

        Assert.Null(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenCourseNotFound()
    {
        var sessionId = Guid.NewGuid();
        _sessionRepo.Setup(r => r.GetByIdAsync(sessionId, default)).ReturnsAsync(new Session { Id = sessionId });
        _courseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Course?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(sessionId, ValidUpdateInput()));

        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    // ── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenExists()
    {
        var id = Guid.NewGuid();
        _sessionRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(new Session { Id = id });

        var result = await _sut.DeleteAsync(id);

        Assert.True(result);
        _sessionRepo.Verify(r => r.DeleteAsync(id, default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _sessionRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Session?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _sessionRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}
