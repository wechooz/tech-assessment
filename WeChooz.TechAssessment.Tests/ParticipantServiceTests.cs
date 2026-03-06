using WeChooz.TechAssessment.Application.Exceptions;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Tests;

public class ParticipantServiceTests
{
    private readonly Mock<IParticipantRepository> _participantRepo = new();
    private readonly Mock<ISessionRepository> _sessionRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ParticipantService _sut;

    public ParticipantServiceTests()
    {
        _sut = new ParticipantService(_participantRepo.Object, _sessionRepo.Object, _unitOfWork.Object);
    }

    private static CreateParticipantInput ValidInput() => new(
        LastName: "Dupont",
        FirstName: "Jean",
        Email: "jean.dupont@example.com",
        CompanyName: "Acme SA");

    private static Session SessionWithCapacity(int maxCapacity) => new()
    {
        Id = Guid.NewGuid(),
        Course = new Course { Id = Guid.NewGuid(), MaxCapacity = maxCapacity }
    };

    // ── GetBySessionIdAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task GetBySessionIdAsync_ReturnsParticipants()
    {
        var sessionId = Guid.NewGuid();
        var participants = new List<Participant>
        {
            new() { Id = Guid.NewGuid(), SessionId = sessionId },
            new() { Id = Guid.NewGuid(), SessionId = sessionId }
        };
        _participantRepo.Setup(r => r.GetBySessionIdAsync(sessionId, default)).ReturnsAsync(participants);

        var result = await _sut.GetBySessionIdAsync(sessionId);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetBySessionIdAsync_ReturnsEmpty_WhenNoParticipants()
    {
        _participantRepo.Setup(r => r.GetBySessionIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync(new List<Participant>());

        var result = await _sut.GetBySessionIdAsync(Guid.NewGuid());

        Assert.Empty(result);
    }

    // ── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ReturnsParticipant_WhenSessionHasCapacity()
    {
        var session = SessionWithCapacity(10);
        var input = ValidInput();
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(5);
        _participantRepo.Setup(r => r.AddAsync(It.IsAny<Participant>(), default))
            .ReturnsAsync((Participant p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(session.Id, input);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(session.Id, result.SessionId);
        Assert.Equal(input.LastName, result.LastName);
        Assert.Equal(input.FirstName, result.FirstName);
        Assert.Equal(input.Email, result.Email);
        Assert.Equal(input.CompanyName, result.CompanyName);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedAt()
    {
        var session = SessionWithCapacity(10);
        var before = DateTime.UtcNow.AddSeconds(-1);
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(0);
        _participantRepo.Setup(r => r.AddAsync(It.IsAny<Participant>(), default))
            .ReturnsAsync((Participant p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(session.Id, ValidInput());

        Assert.True(result.CreatedAt >= before);
    }

    [Fact]
    public async Task CreateAsync_ThrowsNotFoundException_WhenSessionNotFound()
    {
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Session?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(Guid.NewGuid(), ValidInput()));

        _participantRepo.Verify(r => r.AddAsync(It.IsAny<Participant>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsConflictException_WhenSessionIsFull()
    {
        var session = SessionWithCapacity(5);
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(5);

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => _sut.CreateAsync(session.Id, ValidInput()));

        Assert.Equal("Session is full.", ex.Message);
        _participantRepo.Verify(r => r.AddAsync(It.IsAny<Participant>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsConflictException_WhenAtMaxCapacity()
    {
        var session = SessionWithCapacity(1);
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(1);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateAsync(session.Id, ValidInput()));
    }

    [Fact]
    public async Task CreateAsync_Succeeds_WhenOneSpotRemaining()
    {
        var session = SessionWithCapacity(5);
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(4);
        _participantRepo.Setup(r => r.AddAsync(It.IsAny<Participant>(), default))
            .ReturnsAsync((Participant p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(session.Id, ValidInput());

        Assert.NotNull(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_CallsAddAndSaveChanges()
    {
        var session = SessionWithCapacity(10);
        _sessionRepo.Setup(r => r.GetByIdWithCourseAsync(session.Id, default)).ReturnsAsync(session);
        _participantRepo.Setup(r => r.CountBySessionIdAsync(session.Id, default)).ReturnsAsync(0);
        _participantRepo.Setup(r => r.AddAsync(It.IsAny<Participant>(), default))
            .ReturnsAsync((Participant p, CancellationToken _) => p);

        await _sut.CreateAsync(session.Id, ValidInput());

        _participantRepo.Verify(r => r.AddAsync(It.IsAny<Participant>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    // ── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenExists()
    {
        var id = Guid.NewGuid();
        _participantRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(new Participant { Id = id });

        var result = await _sut.DeleteAsync(id);

        Assert.True(result);
        _participantRepo.Verify(r => r.DeleteAsync(id, default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _participantRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Participant?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _participantRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}
