using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Application.Exceptions;

namespace WeChooz.TechAssessment.Tests;

public class CourseServiceTests
{
    private readonly Mock<ICourseRepository> _courseRepo = new();
    private readonly Mock<ISessionRepository> _sessionRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CourseService _sut;

    public CourseServiceTests()
    {
        _sut = new CourseService(_courseRepo.Object,_sessionRepo.Object, _unitOfWork.Object);
    }

    private static CreateCourseInput ValidCreateInput() => new(
        Name: "Droit syndical",
        ShortDescription: "Formation de base",
        LongDescription: "Description longue",
        DurationInDays: 2,
        TargetAudience: TargetAudience.Elu,
        MaxCapacity: 10,
        TrainerFirstName: "Jean",
        TrainerLastName: "Dupont");

    private static UpdateCourseInput ValidUpdateInput() => new(
        Name: "Droit syndical avancé",
        ShortDescription: "Formation avancée",
        LongDescription: "Description longue mise à jour",
        DurationInDays: 3,
        TargetAudience: TargetAudience.PresidentCSE,
        MaxCapacity: 15,
        TrainerFirstName: "Marie",
        TrainerLastName: "Martin");

    // ── GetPagedAsync ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_ReturnsPagedResult()
    {
        var courses = new List<Course>
        {
            new() { Id = Guid.NewGuid(), Name = "A" },
            new() { Id = Guid.NewGuid(), Name = "B" }
        };
        var paged = new PagedResult<Course>(courses, 42, 1, 20);
        _courseRepo.Setup(r => r.GetPagedAsync(1, 20, default)).ReturnsAsync(paged);

        var result = await _sut.GetPagedAsync(1, 20);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(42, result.Total);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
    }

    [Fact]
    public async Task GetPagedAsync_DelegatesToRepository()
    {
        var paged = new PagedResult<Course>([], 0, 3, 10);
        _courseRepo.Setup(r => r.GetPagedAsync(3, 10, default)).ReturnsAsync(paged);

        await _sut.GetPagedAsync(3, 10);

        _courseRepo.Verify(r => r.GetPagedAsync(3, 10, default), Times.Once);
    }

    // ── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsCoursesList()
    {
        var courses = new List<Course> { new() { Id = Guid.NewGuid(), Name = "Cours 1" } };
        _courseRepo.Setup(r => r.GetAllAsync(default)).ReturnsAsync(courses);

        var result = await _sut.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Cours 1", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoCourses()
    {
        _courseRepo.Setup(r => r.GetAllAsync(default)).ReturnsAsync(new List<Course>());

        var result = await _sut.GetAllAsync();

        Assert.Empty(result);
    }

    // ── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ReturnsCourse_WhenExists()
    {
        var id = Guid.NewGuid();
        var course = new Course { Id = id, Name = "Cours A" };
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(course);

        var result = await _sut.GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _courseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Course?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    // ── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ReturnsCourseWithCorrectProperties()
    {
        var input = ValidCreateInput();
        _courseRepo.Setup(r => r.AddAsync(It.IsAny<Course>(), default)).ReturnsAsync((Course c, CancellationToken _) => c);

        var result = await _sut.CreateAsync(input);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(input.Name, result.Name);
        Assert.Equal(input.ShortDescription, result.ShortDescription);
        Assert.Equal(input.DurationInDays, result.DurationInDays);
        Assert.Equal(input.TargetAudience, result.TargetAudience);
        Assert.Equal(input.MaxCapacity, result.MaxCapacity);
        Assert.Equal(input.TrainerFirstName, result.TrainerFirstName);
        Assert.Equal(input.TrainerLastName, result.TrainerLastName);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedAtAndUpdatedAt()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        _courseRepo.Setup(r => r.AddAsync(It.IsAny<Course>(), default)).ReturnsAsync((Course c, CancellationToken _) => c);

        var result = await _sut.CreateAsync(ValidCreateInput());

        Assert.True(result.CreatedAt >= before);
        Assert.Equal(result.CreatedAt, result.UpdatedAt);
    }

    [Fact]
    public async Task CreateAsync_CallsAddAndSaveChanges()
    {
        _courseRepo.Setup(r => r.AddAsync(It.IsAny<Course>(), default)).ReturnsAsync((Course c, CancellationToken _) => c);

        await _sut.CreateAsync(ValidCreateInput());

        _courseRepo.Verify(r => r.AddAsync(It.IsAny<Course>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    // ── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedCourse_WhenExists()
    {
        var id = Guid.NewGuid();
        var existing = new Course { Id = id, Name = "Ancien nom" };
        var input = ValidUpdateInput();
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(existing);

        var result = await _sut.UpdateAsync(id, input);

        Assert.NotNull(result);
        Assert.Equal(input.Name, result.Name);
        Assert.Equal(input.DurationInDays, result.DurationInDays);
        Assert.Equal(input.MaxCapacity, result.MaxCapacity);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenNotFound()
    {
        _courseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Course?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), ValidUpdateInput());

        Assert.Null(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUpdatedAt()
    {
        var id = Guid.NewGuid();
        var before = DateTime.UtcNow.AddSeconds(-1);
        var existing = new Course { Id = id, UpdatedAt = before.AddDays(-1) };
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(existing);

        var result = await _sut.UpdateAsync(id, ValidUpdateInput());

        Assert.True(result!.UpdatedAt >= before);
    }

    [Fact]
    public async Task UpdateAsync_CallsUpdateAndSaveChanges_WhenExists()
    {
        var id = Guid.NewGuid();
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(new Course { Id = id });

        await _sut.UpdateAsync(id, ValidUpdateInput());

        _courseRepo.Verify(r => r.UpdateAsync(It.IsAny<Course>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    // ── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenExists()
    {
        var id = Guid.NewGuid();
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(new Course { Id = id });
        _sessionRepo.Setup(r => r.GetByCourseIdAsync(id, default)).ReturnsAsync(new List<Session>());

        var result = await _sut.DeleteAsync(id);

        Assert.True(result);
        _courseRepo.Verify(r => r.DeleteAsync(id, default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_AlsoDeletesLinkedSessions()
    {
        var id = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        _courseRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(new Course { Id = id });
        _sessionRepo.Setup(r => r.GetByCourseIdAsync(id, default))
            .ReturnsAsync(new List<Session> { new() { Id = sessionId } });

        await _sut.DeleteAsync(id);

        _sessionRepo.Verify(r => r.DeleteAsync(sessionId, default), Times.Once);
        _courseRepo.Verify(r => r.DeleteAsync(id, default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _courseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Course?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _courseRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), default), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}
